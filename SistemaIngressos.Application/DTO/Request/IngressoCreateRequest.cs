namespace SistemaIngressos.Application.DTO.Request;

public class IngressoCreateRequest
{
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
}
