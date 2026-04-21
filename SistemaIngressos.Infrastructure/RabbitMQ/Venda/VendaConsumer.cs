
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SistemaIngressos.Domain.Entidades;
using SistemaIngressos.Domain.Interfaces;
using System.Text;
using System.Text.Json;

namespace SistemaIngressos.Infrastructure.RabbitMQ.Venda;

public class VendaConsumer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<VendaConsumer> _logger;
    private IConnection _connection;
    private IChannel? _channel;
    private string _queueName;

    public VendaConsumer(
        IConnection connection,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<VendaConsumer> logger)
    {
        _connection = connection;
        _scopeFactory = scopeFactory;
        _queueName = configuration["RabbitMQ:QueueName"] ?? "venda_queue";
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = await _connection.CreateChannelAsync();

        await _channel.QueueDeclareAsync(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object>
            {
                { "x-dead-letter-exchange","" },
                { "x-dead-letter-routing-key", "venda_queue_dlq"}
            }
        );

        await _channel.QueueDeclareAsync(
            queue: "venda_queue_dlq",
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        // Processa 1 mensagem por vez
        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var venda = JsonSerializer.Deserialize<Domain.Entidades.Venda>(json)!;

                _logger.LogInformation("Venda recebida: {VendaId}", venda.Id);

                using var scope = _scopeFactory.CreateScope();
                var ingressoRepo = scope.ServiceProvider.GetRequiredService<IIngressoRepository>();
                var vendaRepo = scope.ServiceProvider.GetRequiredService<IVendaRepository>();

                var ingresso = await ingressoRepo.ObterPorIdAsync(venda.IngressoId)
                    ?? throw new Exception($"Ingresso {venda.IngressoId} não encontrado.");

                if(venda.Quantidade > ingresso.QuantidadeEstoque)
                    throw new InvalidOperationException($"Quantidade de ingressos na venda supera quantidade no estoque.");

                // Regra de negócio no Domain
                ingresso.AtualizarEstoque(venda.Quantidade);

                //await ingressoRepo.AtualizarAsync(ingresso);
                await vendaRepo.CriarVenda(venda);

                _logger.LogInformation($"Venda processada. Estoque atualizado para ingresso {ingresso.Descricao}");

                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
            catch(InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Erro de negócio. Enviando para DLQ.");
                await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar venda. Recolocando na fila.");
                await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        await _channel.BasicConsumeAsync(
            queue: _queueName,
            autoAck: false,
            consumer: consumer
        );

        // Mantém o consumer vivo enquanto a aplicação rodar
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null) await _channel.DisposeAsync();
        if (_connection is not null) await _connection.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}