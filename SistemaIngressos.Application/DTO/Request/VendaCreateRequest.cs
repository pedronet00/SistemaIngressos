namespace SistemaIngressos.Application.DTO.Request;

public class VendaCreateRequest
{
    public Guid IngressoId { get; set; }
    public int Quantidade { get; set; }
}
