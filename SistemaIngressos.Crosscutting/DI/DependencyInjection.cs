using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using SistemaIngressos.Application.Interfaces;
using SistemaIngressos.Application.Services;
using SistemaIngressos.Domain.Interfaces;
using SistemaIngressos.Infrastructure.Context;
using SistemaIngressos.Infrastructure.RabbitMQ;
using SistemaIngressos.Infrastructure.RabbitMQ.Venda;
using SistemaIngressos.Infrastructure.Repositories;

namespace SistemaIngressos.Crosscutting.DI;

public static class DependencyInjection
{
    public static async Task<IServiceCollection> AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        #region DB
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(
            configuration.GetConnectionString("DefaultConnection"),
            sqlite => sqlite.MigrationsAssembly("SistemaIngressos.Infrastructure"
        )));
        #endregion

        #region Repositories
        services.AddScoped<IIngressoRepository, IngressoRepository>();
        services.AddScoped<IVendaRepository, VendaRepository>();
        #endregion

        #region Services
        services.AddScoped<IIngressoService, IngressoService>();
        services.AddScoped<IVendaService, VendaService>();
        #endregion

        #region RabbitMQ
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest",
        };

        var connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();

        services.AddSingleton(connection);
        services.AddSingleton<IVendaPublisher, VendaPublisher>();
        services.AddHostedService<VendaConsumer>();
        
        #endregion

        return services;
    }
}
