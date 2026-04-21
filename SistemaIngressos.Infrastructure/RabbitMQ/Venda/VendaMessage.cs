namespace SistemaIngressos.Infrastructure.RabbitMQ.Venda;

public record VendaMessage(
    Guid VendaId,
    Guid IngressoId,
    int Quantidade,
    decimal ValorTotal,
    DateTime DataVenda
);
