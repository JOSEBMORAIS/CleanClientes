using Clientes.Application.DTOs;
using Clientes.Application.Abstractions;
using Clientes.Domain.Entidades;
using Clientes.Domain.Interfaces;

namespace Clientes.Application.UsesCases;

public sealed class CriarPedidoUseCase
{
    private readonly IPedidoRepository _repository;
    private readonly IProdutoConsulta _produtoConsulta;

    public CriarPedidoUseCase(
        IPedidoRepository repository,
        IProdutoConsulta produtoConsulta)
    {
        _repository = repository;
        _produtoConsulta = produtoConsulta;
    }

    public async Task<Guid> ExecuteAsync(
        CriarPedidoDto dto,
        CancellationToken cancellationToken)
    {
        var pedido = Pedido.Criar(
            dto.IdCliente,
            dto.UsuarioCadastro,
            dto.Observacao);

        foreach (var itemDto in dto.Itens)
        {
            var produto = await _produtoConsulta.ObterPorIdAsync(
                itemDto.IdProduto,
                cancellationToken);

            if (produto is null)
                throw new InvalidOperationException(
                    $"Produto {itemDto.IdProduto} não encontrado.");

            if (!produto.Ativo)
                throw new InvalidOperationException(
                    $"Produto {produto.Descricao} está inativo.");

            var item = PedidoItem.Criar(
                produto.Id,
                produto.Codigo,
                produto.Descricao,
                itemDto.Quantidade,
                produto.PrecoVenda);

            pedido.AdicionarItem(item);
        }

        await _repository.AdicionarAsync(
            pedido,
            cancellationToken);

        return pedido.Id;
    }
}
