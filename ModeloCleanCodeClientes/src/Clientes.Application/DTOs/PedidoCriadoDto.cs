
namespace Clientes.Application.DTOs.Pedidos;

public sealed record PedidoCriadoDto(
    Guid Id,
    long NumeroPedido,
    Guid IdCliente,
    DateTime DataPedido,
    decimal ValorTotal,
    byte Status
);
