
using Clientes.Domain.Enums;

namespace Clientes.Domain.Entidades;

public sealed class Pedido
{
    private readonly List<PedidoItem> _itens = [];

    private Pedido()
    {
    }

    public Guid Id { get; private set; }

    public long NumeroPedido { get; private set; }

    public Guid IdCliente { get; private set; }

    public DateTime DataPedido { get; private set; }

    public DateTime? DataPrevisaoEntrega { get; private set; }

    public DateTime? DataAtendimento { get; private set; }

    public StatusPedido Status { get; private set; }

    public decimal ValorTotal { get; private set; }

    public decimal ValorAtendido { get; private set; }

    public string? Observacao { get; private set; }

    public string? MotivoCancelamento { get; private set; }

    public string UsuarioCadastro { get; private set; } = string.Empty;

    public DateTime DataCadastro { get; private set; }

    public DateTime? DataAlteracao { get; private set; }

    public IReadOnlyCollection<PedidoItem> Itens => _itens.AsReadOnly();

    public static Pedido Criar(
        Guid idCliente,
        string usuarioCadastro,
        string? observacao)
    {
        if (idCliente == Guid.Empty)
            throw new ArgumentException("Cliente inválido.");

        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            IdCliente = idCliente,
            DataPedido = DateTime.Now,
            Status = StatusPedido.Pendente,
            UsuarioCadastro = usuarioCadastro,
            Observacao = observacao,
            DataCadastro = DateTime.Now
        };

        return pedido;
    }

    public void AdicionarItem(PedidoItem item)
    {
        if (Status == StatusPedido.Cancelado)
            throw new InvalidOperationException(
                "Pedido cancelado.");

        _itens.Add(item);

        AtualizarTotais();
    }
    private void AtualizarTotais()
    {
        ValorTotal = _itens.Sum(x => x.ValorTotal);

        ValorAtendido = _itens.Sum(
            x => x.QuantidadeAtendida * x.ValorUnitario);

        AtualizarStatus();
    }

    private void AtualizarStatus()
    {
        if (ValorAtendido == 0)
        {
            Status = StatusPedido.Pendente;
            return;
        }

        if (_itens.All(x => x.QuantidadeAtendida == x.Quantidade))
        {
            Status = StatusPedido.AtendidoTotal;
            return;
        }

        Status = StatusPedido.AtendidoParcial;
    }
        
}
