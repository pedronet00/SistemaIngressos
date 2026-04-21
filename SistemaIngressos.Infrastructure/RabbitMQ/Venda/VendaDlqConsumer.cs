using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SistemaIngressos.Infrastructure.RabbitMQ.Venda;

// Infrastructure/RabbitMQ/Venda/VendaDlqConsumer.cs
public class VendaDlqConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IConfiguration _configuration;
    private readonly ILogger<VendaDlqConsumer> _logger;

    public VendaDlqConsumer(
        IConnection connection,
        IConfiguration configuration,
        ILogger<VendaDlqConsumer> logger)
    {
        _connection = connection;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var channel = await _connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "venda_queue_dlq",
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            var venda = JsonSerializer.Deserialize<VendaMessage>(json)!;

            _logger.LogWarning("Venda {VendaId} falhou. Notificando {Email}.", venda.VendaId);

            // aqui você chama o EmailService
            // await _emailService.EnviarFalhaAsync(venda);

            await channel.BasicAckAsync(ea.DeliveryTag, false);
        };

        await channel.BasicConsumeAsync("venda_queue_dlq", autoAck: false, consumer: consumer);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
