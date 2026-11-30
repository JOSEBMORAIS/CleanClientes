using Clientes.Application.DTOs;

namespace Clientes.Application.Abstractions;

public interface IProdutoConsulta
{
    Task<ProdutoConsultaDto> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken);
}