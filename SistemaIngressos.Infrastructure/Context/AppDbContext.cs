using Microsoft.EntityFrameworkCore;
using SistemaIngressos.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SistemaIngressos.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public DbSet<Ingresso> Ingressos { get; set; }
    public DbSet<Venda> Vendas { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
