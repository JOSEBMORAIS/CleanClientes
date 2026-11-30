using Clientes.Domain.Interfaces;
using Clientes.Domain.Entidades;

namespace Clientes.Application.UsesCases;

public class ObterClientePorIdUseCase
{
    private readonly IClienteRepository _repository;

    public ObterClientePorIdUseCase(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Cliente?> ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(id, cancellationToken);
    }
}
