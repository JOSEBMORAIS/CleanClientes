using Clientes.Application.Abstractions;
using Clientes.Application.DTOs;
using Clientes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Clientes.Infrastructure.Repositories;

public sealed class ProdutoConsulta : IProdutoConsulta
{
    private readonly ClientesDbContext _context;

    public ProdutoConsulta(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task<ProdutoConsultaDto?> ObterPorIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Produtos
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ProdutoConsultaDto(
                x.Id,
                x.Codigo,
                x.Descricao,
                x.PrecoVenda,
                x.Ativo))
            .FirstOrDefaultAsync(cancellationToken);
    }
}