namespace Clientes.Domain.Enums;

public enum StatusPedido : byte
{
    Pendente = 1,
    AtendidoParcial = 2,
    AtendidoTotal = 3,
    Cancelado = 4
}