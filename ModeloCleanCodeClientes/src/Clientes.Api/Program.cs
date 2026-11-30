using Clientes.Api.Endpoints;
using Clientes.Application.Clientes.CriarCliente;
using Clientes.Application.UsesCases;
using Clientes.Domain.Interfaces;
using Clientes.Infrastructure;
using Clientes.Infrastructure.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<CriarClienteHandler>();
builder.Services.AddScoped<ListarClientesUseCase>();
builder.Services.AddScoped<ObterClientePorIdUseCase>();
builder.Services.AddScoped<ExcluirClienteUseCase>();
builder.Services.AddScoped<CriarPedidoUseCase>();
builder.Services.AddScoped<ListarPedidosUseCase>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Configure a connection string DefaultConnection.");

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Interface visual da documenta��o
    app.MapScalarApiReference();
}

app.MapClienteEndpoints();
app.MapPedidoEndpoints();

app.Run();
