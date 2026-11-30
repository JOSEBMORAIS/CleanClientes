using Clientes.Domain.Entidades;

namespace Clientes.Domain.Interfaces;

public interface IPedidoRepository
{
    Task AdicionarAsync(
        Pedido pedido,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<Pedido>> ListarTodosPedidosAsync(CancellationToken cancellationToken);
}
