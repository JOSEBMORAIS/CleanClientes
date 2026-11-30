
using Clientes.Domain.Interfaces;

namespace Clientes.Application.UsesCases
{
    public class ExcluirClienteUseCase
    {
        private readonly IClienteRepository _repository;
        public ExcluirClienteUseCase(IClienteRepository repository)
        {
            _repository = repository;
        }
        public async Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _repository.ExcluirAsync(id, cancellationToken);
        }
    }
}


