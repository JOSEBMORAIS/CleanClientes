using Clientes.Application.Abstractions;
using Clientes.Domain.Entidades;

namespace Clientes.Application.Clientes.CriarCliente;

public sealed class CriarClienteHandler
{
    private readonly IClienteRepository _clienteRepository;

    public CriarClienteHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<ClienteCriadoResponse> HandleAsync(
        CriarClienteRequest request,
        CancellationToken cancellationToken)
    {
        // A entidade protege as regras básicas do domínio.
        var cliente = Cliente.Criar(request.Nome, request.Email);

        // A aplicação coordena o caso de uso e verifica a duplicidade.
        var emailExiste = await _clienteRepository.ExistePorEmailAsync(
            cliente.Email,
            cancellationToken);

        if (emailExiste)
            throw new ClienteJaCadastradoException(cliente.Email);

        await _clienteRepository.AdicionarAsync(cliente, cancellationToken);

        return new ClienteCriadoResponse(
            cliente.Id,
            cliente.Nome,
            cliente.Email);
    }
}
