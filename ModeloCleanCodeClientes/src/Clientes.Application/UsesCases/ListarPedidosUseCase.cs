using Clientes.Domain.Interfaces;
using Clientes.Domain.Entidades;

namespace Clientes.Application.UsesCases
{
    public class ListarPedidosUseCase
    {
        private readonly IPedidoRepository _repository;

        public ListarPedidosUseCase(IPedidoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<Pedido>> ExecuteAsync(CancellationToken cancellationToken)
        {
            var pedidos = await _repository.ListarTodosPedidosAsync(cancellationToken);
            return pedidos;  //await _repository.ListarTodosAsync(cancellationToken);
        }
    }
}
