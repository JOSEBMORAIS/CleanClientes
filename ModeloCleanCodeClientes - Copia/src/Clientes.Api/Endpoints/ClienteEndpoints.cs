using Clientes.Application.Clientes.CriarCliente;
using Clientes.Application.UsesCase;
using Microsoft.AspNetCore.Routing;

namespace Clientes.Api.Endpoints;

public static class ClienteEndpoints
{
    public static IEndpointRouteBuilder MapClienteEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/clientes")
            .WithTags("Clientes");
    
        group.MapGet("/", async (
            ListarClientesUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var clientes = await useCase.ExecuteAsync(cancellationToken);

            return Results.Ok(clientes);
        })
        .WithName("ListarClientes")
        .WithSummary("Lista todos os clientes");

        group.MapPost("/", async (
            CriarClienteRequest request,
            CriarClienteHandler handler,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var cliente = await handler.HandleAsync(request, cancellationToken);

                return Results.Created($"/clientes/{cliente.Id}", cliente);
            }
            catch (ClienteJaCadastradoException ex)
            {
                return Results.Conflict(new { mensagem = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { mensagem = ex.Message });
            }
        })
        .WithName("CriarCliente")
        .WithSummary("Cadastra um cliente");

        group.MapGet("/{id:guid}", async (
        Guid id,
        ObterClientePorIdUseCase useCase,
        CancellationToken cancellationToken) =>
        {
            var cliente = await useCase.ExecuteAsync(
                id, cancellationToken);

            return cliente is null
                ? Results.NotFound()
                : Results.Ok(cliente);
        })
        .WithName("ObterClientePorId")
        .WithSummary("Obtém um cliente pelo código");

        return endpoints;
    }
}
