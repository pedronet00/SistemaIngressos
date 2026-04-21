using SistemaIngressos.Domain.Entidades;

namespace SistemaIngressos.Domain.Interfaces;

public interface IIngressoRepository
{
    Task<Ingresso> CriarIngresso(Ingresso ingresso);

    Task<Ingresso> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Ingresso>> ListarIngressos();
}
