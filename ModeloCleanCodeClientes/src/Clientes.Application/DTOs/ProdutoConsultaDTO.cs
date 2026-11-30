namespace Clientes.Application.DTOs;

public sealed record ProdutoConsultaDto(
    Guid Id,
    string Codigo,
    string Descricao,
    decimal PrecoVenda,
    bool Ativo
);