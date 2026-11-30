using Clientes.Application.Abstractions;
using Clientes.Domain.Interfaces;
using Clientes.Infrastructure.Persistence;
using Clientes.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Clientes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString
    )
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException(
                "A connection string não foi configurada.",
                nameof(connectionString)
            );

        services.AddDbContext<ClientesDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IClienteRepository, ClienteRepository>(); 
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IProdutoConsulta, ProdutoConsulta>();

        return services;
    }
}

