
using Clientes.Domain.Entidades;
using Clientes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Clientes.Domain.Interfaces;

namespace Clientes.Infrastructure.Repositories;

public sealed class PedidoRepository : IPedidoRepository
{
    private readonly ClientesDbContext _context;

    public PedidoRepository(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        Pedido pedido,
        CancellationToken cancellationToken)
    {
        await _context.Pedidos.AddAsync(
            pedido,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    //public async Task<IReadOnlyList<Pedido>> ListarTodosAsync(
    //    CancellationToken cancellationToken)
    //{
    //    return await _context.Pedidos
    //        .AsNoTracking()
    //        .Include(x => x.Itens)
    //        .ToListAsync(cancellationToken);
   // }

    public async Task<Pedido?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Pedidos
            .Include(x => x.Itens)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<bool> ExcluirAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var pedido = await _context.Pedidos
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (pedido is null)
            return false;

        _context.Pedidos.Remove(pedido);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }


    public async Task<IReadOnlyList<Pedido>> ListarTodosPedidosAsync(CancellationToken cancellationToken)
    {
        var query = _context
        .Pedidos
        .AsNoTracking()
        .Include(p => p.Itens)
        .OrderBy(p => p.Id);

        var sql = query.ToQueryString();

       // Console.WriteLine("SQL GERADO PELO EF CORE:");
       //  Console.WriteLine(sql);

        return await query.ToListAsync(cancellationToken);
    }
}
