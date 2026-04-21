using SistemaIngressos.Domain.Entidades;

namespace SistemaIngressos.Domain.Interfaces;

public interface IVendaRepository
{
    Task<Venda> CriarVenda(Venda venda);

    Task<IEnumerable<Venda>> Listar();
}
