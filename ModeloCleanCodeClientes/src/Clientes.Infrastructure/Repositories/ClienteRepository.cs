using Clientes.Domain.Interfaces;
using Clientes.Domain.Entidades;
using Clientes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clientes.Infrastructure.Repositories;

public sealed class ClienteRepository : IClienteRepository
{
    private readonly ClientesDbContext _dbContext;

    public ClienteRepository(ClientesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistePorEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _dbContext
            .Clientes.AsNoTracking()
            .AnyAsync(x => x.Email == email, cancellationToken);
    }

    public async Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        await _dbContext.Clientes.AddAsync(cliente, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Cliente>> ListarTodosAsync(CancellationToken cancellationToken)
    {
        return await _dbContext
            .Clientes.AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext
            .Clientes.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<bool> ExcluirAsync(
    Guid id,
    CancellationToken cancellationToken)
    {
        var cliente = await _dbContext.Clientes
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (cliente is null)
            return false;

        _dbContext.Clientes.Remove(cliente);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
