
using Clientes.Application.DTOs;
using Clientes.Application.UsesCases;
using Microsoft.AspNetCore.Mvc;

namespace Clientes.Api.Endpoints;

public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/pedidos")
            .WithTags("Pedidos");


        group.MapPost("/", async (
            CriarPedidoDto dto,
            CriarPedidoUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var resultado = await useCase.ExecuteAsync(
                dto,
                cancellationToken);


            return Results.Created(
                $"/pedidos/{resultado}",  //.id do pedido criado
                resultado);
        })
        .WithName("CriarPedido")
        .WithSummary("Incluir um novo pedido")
        .Produces<CriarPedidoDto>(StatusCodes.Status201Created);

        group
           .MapGet(
               "/",
               async ([FromServices] ListarPedidosUseCase useCase, CancellationToken cancellationToken) =>
               {
                   var pedidos = await useCase.ExecuteAsync(cancellationToken);

                   return Results.Ok(pedidos);
               }
           )
           .WithName("ListarPedido")
           .WithSummary("Lista todos os pedidos");


    }
}
