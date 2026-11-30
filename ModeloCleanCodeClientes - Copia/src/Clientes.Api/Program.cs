using Clientes.Api.Endpoints;
using Clientes.Application.Clientes.CriarCliente;
using Clientes.Application.UsesCase;
using Clientes.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();
builder.Services.AddScoped<CriarClienteHandler>();
builder.Services.AddScoped<ListarClientesUseCase>();
            builder.Services.AddScoped<ObterClientePorIdUseCase>();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Configure a connection string DefaultConnection.");

                                        builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Interface visual da documentação
    app.MapScalarApiReference();
}

app.MapClienteEndpoints();

app.Run();