using Microsoft.EntityFrameworkCore;
using SistemaIngressos.Domain.Entidades;
using SistemaIngressos.Domain.Interfaces;
using SistemaIngressos.Infrastructure.Context;

namespace SistemaIngressos.Infrastructure.Repositories;

public class IngressoRepository : IIngressoRepository
{
    private readonly AppDbContext _context;

    public IngressoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ingresso> CriarIngresso(Ingresso ingresso)
    {
        var result = await _context.Ingressos.AddAsync(ingresso);
        await _context.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<IEnumerable<Ingresso>> ListarIngressos()
    {
        return await _context.Ingressos.ToListAsync();
    }

    public async Task<Ingresso> ObterPorIdAsync(Guid id)
    {
        var ingresso = await _context.Ingressos.FindAsync(id);
        if (ingresso is null)
            throw new KeyNotFoundException($"Ingresso {id} não encontrado.");
        return ingresso;
    }
}
