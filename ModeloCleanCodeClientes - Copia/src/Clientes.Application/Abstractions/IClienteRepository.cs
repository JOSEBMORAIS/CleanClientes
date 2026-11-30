using Clientes.Domain.Entidades;

namespace Clientes.Application.Abstractions;

public interface IClienteRepository
{
    Task<bool> ExistePorEmailAsync(string email, CancellationToken cancellationToken);
    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken);
    Task<IReadOnlyList<Cliente>> ListarTodosAsync(CancellationToken cancellationToken);
    Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
}
