using Microsoft.EntityFrameworkCore;
using SistemaIngressos.Domain.Entidades;
using SistemaIngressos.Domain.Interfaces;
using SistemaIngressos.Infrastructure.Context;

namespace SistemaIngressos.Infrastructure.Repositories;

public class VendaRepository : IVendaRepository
{
    private readonly AppDbContext _context;

    public VendaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Venda> CriarVenda(Venda venda)
    {
        var result = await _context.Vendas.AddAsync(venda);
        await _context.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<IEnumerable<Venda>> Listar()
    {
        return await _context.Vendas.ToListAsync();
    }
}
