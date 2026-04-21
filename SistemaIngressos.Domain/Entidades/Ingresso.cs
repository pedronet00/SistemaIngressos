namespace SistemaIngressos.Domain.Entidades;

public class Ingresso
{
    public Guid Id { get; set; }

    public string Descricao { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int QuantidadeEstoque { get; set; }

    public Ingresso(Guid id, string descricao, decimal preco, int quantidadeEstoque)
    {
        Id = id;
        Descricao = descricao;
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
    }

    public void AtualizarEstoque(int quantidadeVendida)
    {
        QuantidadeEstoque -= quantidadeVendida;
    }
}
