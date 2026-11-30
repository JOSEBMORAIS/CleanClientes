using Clientes.Domain.Interfaces;
using Clientes.Domain.Entidades;

namespace Clientes.Application.UsesCases
{
    public class ListarClientesUseCase
    {
        private readonly IClienteRepository _repository;

        public ListarClientesUseCase(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<Cliente>> ExecuteAsync(CancellationToken cancellationToken)
        {
            var clientes = await _repository.ListarTodosAsync(cancellationToken);
           //-- var clienteAtual = clientes.FirstOrDefault(c => c.Id == Guid.Parse("53333333333335"));
           // var emailAtualizado = clienteAtual?.Email;

            return clientes;  //await _repository.ListarTodosAsync(cancellationToken);
        }
    }
}
