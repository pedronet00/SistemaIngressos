namespace SistemaIngressos.Domain.Entidades;

public class Venda
{
    public Guid Id { get; set; }

    public Guid IngressoId { get; set; }

    public int Quantidade { get; set; }

    public decimal ValorTotal { get; set; }

    public DateTime DataVenda { get; set; }
    
    public Venda() { }

    public Venda(Guid id, Guid ingressoId, int quantidade, decimal valorTotal, DateTime dataVenda)
    {
        Id = id;
        IngressoId = ingressoId;
        Quantidade = quantidade;
        ValorTotal = valorTotal;
        DataVenda = dataVenda;
    }
}
