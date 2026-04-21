using SistemaIngressos.Application.DTO.Request;
using SistemaIngressos.Application.Interfaces;
using SistemaIngressos.Domain.Entidades;
using SistemaIngressos.Domain.Interfaces;

namespace SistemaIngressos.Application.Services;

public class IngressoService : IIngressoService
{
    private readonly IIngressoRepository _repo;

    public IngressoService(IIngressoRepository repo)
    {
        _repo = repo;
    }

    public async Task<Ingresso> CriarIngresso(IngressoCreateRequest ingresso)
    {
        var novoIngresso = new Ingresso(Guid.NewGuid(),ingresso.Descricao,ingresso.Preco,ingresso.QuantidadeEstoque);

        return await _repo.CriarIngresso(novoIngresso);
    }

    public async Task<IEnumerable<Ingresso>> ListarIngressos()
    {
        return await _repo.ListarIngressos();
    }
}
