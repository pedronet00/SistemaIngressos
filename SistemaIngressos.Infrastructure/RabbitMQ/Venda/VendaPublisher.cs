using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using SistemaIngressos.Domain.Interfaces;
using System.Text;
using System.Text.Json;

namespace SistemaIngressos.Infrastructure.RabbitMQ.Venda;

public class VendaPublisher : IVendaPublisher
{
    private IConnection _connection;
    private IChannel? _channel;
    private string _queueName;

    public VendaPublisher(IConnection connection, IConfiguration configuration)
    {
        _connection = connection;
        _queueName = configuration["RabbitMQ:QueueName"] ?? "venda_queue";
    }

    private async Task InicializarAsync()
    {
        if (_channel is not null) return;

        _channel = await _connection.CreateChannelAsync();
    }

    public async Task PublicarAsync<T>(T mensagem) where T : class
    {
        await InicializarAsync();

        var json = JsonSerializer.Serialize(mensagem);
        var body = Encoding.UTF8.GetBytes(json);

        var props = new BasicProperties { Persistent = true };

        await _channel!.BasicPublishAsync(
            exchange: "",
            routingKey: _queueName,
            mandatory: false,
            basicProperties: props,
            body: body
        );
    }
}