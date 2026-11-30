namespace Clientes.Application.DTOs;

public sealed record CriarPedidoDto(
    Guid IdCliente,
    string UsuarioCadastro,
    List<CriarPedidoItemDto> Itens,
    string? Observacao
);

public sealed record CriarPedidoItemDto(
    Guid IdProduto,
    decimal Quantidade
);