namespace Clientes.Application.Clientes.CriarCliente;

public sealed class ClienteJaCadastradoException : Exception
{
    public ClienteJaCadastradoException(string email)
        : base($"Já existe um cliente cadastrado com o e-mail '{email}'.")
    {
    }
}
