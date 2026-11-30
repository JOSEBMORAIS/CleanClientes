using Clientes.Domain.Entidades;

namespace Clientes.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task<IReadOnlyList<Cliente>> ListarTodosAsync(CancellationToken cancellationToken);

        Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

        Task<bool> ExcluirAsync(
      Guid id,
      CancellationToken cancellationToken);
        Task<bool> ExistePorEmailAsync(string email, CancellationToken cancellationToken);
        Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken);
    }
}
