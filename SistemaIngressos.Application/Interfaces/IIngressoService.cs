using SistemaIngressos.Application.DTO.Request;
using SistemaIngressos.Domain.Entidades;

namespace SistemaIngressos.Application.Interfaces;

public interface IIngressoService
{
    Task<Ingresso> CriarIngresso(IngressoCreateRequest ingresso);

    Task<IEnumerable<Ingresso>> ListarIngressos();
}
