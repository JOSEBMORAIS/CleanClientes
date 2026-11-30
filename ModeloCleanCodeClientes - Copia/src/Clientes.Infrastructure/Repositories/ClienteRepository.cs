using Clientes.Application.Abstractions;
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

    public Task<bool> ExistePorEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        return _dbContext.Clientes
            .AsNoTracking()
            .AnyAsync(x => x.Email == email, cancellationToken);
    }

    public async Task AdicionarAsync(
        Cliente cliente,
        CancellationToken cancellationToken)
    {
        await _dbContext.Clientes.AddAsync(cliente, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Cliente>> ListarTodosAsync(
    CancellationToken cancellationToken)
    {
        return await _dbContext.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<Cliente?> ObterPorIdAsync(
    Guid id,
    CancellationToken cancellationToken)
    {
        return await _dbContext.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

}
