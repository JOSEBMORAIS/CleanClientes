using Clientes.Application.Abstractions;
using Clientes.Domain.Entidades;

namespace Clientes.Application.UsesCase
{
    public class ListarClientesUseCase
    {
        private readonly IClienteRepository _repository;

        public ListarClientesUseCase(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<Cliente>> ExecuteAsync(
            CancellationToken cancellationToken)
        {
            return await _repository.ListarTodosAsync(cancellationToken);
        }
    }
}


 