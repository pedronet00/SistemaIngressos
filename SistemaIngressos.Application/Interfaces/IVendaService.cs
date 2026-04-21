using SistemaIngressos.Application.DTO.Request;
using SistemaIngressos.Domain.Entidades;
using SistemaIngressos.Infrastructure.RabbitMQ.Venda;

namespace SistemaIngressos.Application.Interfaces;

public interface IVendaService
{
    Task<VendaMessage> CriarVenda(VendaCreateRequest venda);

    Task<IEnumerable<Venda>> Listar();
}
