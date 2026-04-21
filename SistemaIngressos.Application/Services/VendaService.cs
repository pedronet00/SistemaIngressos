using SistemaIngressos.Application.DTO.Request;
using SistemaIngressos.Application.Interfaces;
using SistemaIngressos.Domain.Entidades;
using SistemaIngressos.Domain.Interfaces;
using SistemaIngressos.Infrastructure.RabbitMQ.Venda;

namespace SistemaIngressos.Application.Services;

public class VendaService : IVendaService
{
    private readonly IVendaRepository _repo;
    private readonly IVendaPublisher _publisher;

    public VendaService(IVendaRepository repo, IVendaPublisher publisher)
    {
        _repo = repo;
        _publisher = publisher;
    }

    public async Task<VendaMessage> CriarVenda(VendaCreateRequest venda)
    {
        var novaVenda = new VendaMessage
        (Guid.NewGuid(),venda.IngressoId,venda.Quantidade,0,DateTime.UtcNow);

        // Service só vai publicar na fila, ainda sem regras de negócio.
        await _publisher.PublicarAsync(novaVenda);

        return novaVenda;
    }

    public async Task<IEnumerable<Venda>> Listar()
    {
        return await _repo.Listar();
    }
}
