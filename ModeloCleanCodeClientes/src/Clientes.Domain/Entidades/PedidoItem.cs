namespace Clientes.Domain.Entidades;

public sealed class PedidoItem
{
    private PedidoItem()
    {
    }

    public Guid Id { get; private set; }

    public Guid IdPedido { get; private set; }

    public Guid IdProduto { get; private set; }

    public string CodigoProduto { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public decimal Quantidade { get; private set; }

    public decimal QuantidadeAtendida { get; private set; }

    public decimal ValorUnitario { get; private set; }

    public decimal ValorTotal => Quantidade * ValorUnitario;

    public DateTime DataCadastro { get; private set; }

    public DateTime? DataAlteracao { get; private set; }

    public static PedidoItem Criar(
        Guid idProduto,
        string codigoProduto,
        string descricao,
        decimal quantidade,
        decimal valorUnitario)
    {
        if (idProduto == Guid.Empty)
            throw new ArgumentException("Produto inválido.");

        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");

        if (valorUnitario < 0)
            throw new ArgumentException("Valor unitário inválido.");

        return new PedidoItem
        {
            Id = Guid.NewGuid(),
            IdProduto = idProduto,
            CodigoProduto = codigoProduto,
            Descricao = descricao,
            Quantidade = quantidade,
            QuantidadeAtendida = 0,
            ValorUnitario = valorUnitario,
            DataCadastro = DateTime.Now
        };
    }
}