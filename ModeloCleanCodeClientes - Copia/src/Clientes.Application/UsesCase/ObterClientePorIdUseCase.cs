using Clientes.Domain.Interfaces;
using Clientes.Application.Abstractions;
using Clientes.Domain.Entidades;

namespace Clientes.Application.UsesCase;

public class ObterClientePorIdUseCase
{
    private readonly Abstractions.IClienteRepository _repository;

    public ObterClientePorIdUseCase(
        Abstractions.IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Cliente?> ExecuteAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(
            id, cancellationToken);
    }
} 