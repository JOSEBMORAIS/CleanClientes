using System.Net.Mail;

namespace Clientes.Domain.Entidades;

public sealed class Cliente
{
    // Construtor privado utilizado pelo Entity Framework Core.
    private Cliente(Guid id)
    {
        Nome = string.Empty;
        Email = string.Empty;
        Id = id;
    }

    private Cliente(string nome, string email)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Email = email;
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }

    public static Cliente Criar(string nome, string email)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.", nameof(nome));

        if (nome.Trim().Length > 150)
            throw new ArgumentException("O nome deve ter no máximo 150 caracteres.", nameof(nome));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("O e-mail é obrigatório.", nameof(email));

        var emailNormalizado = email.Trim().ToLowerInvariant();

        if (
            !MailAddress.TryCreate(emailNormalizado, out var endereco)
            || !string.Equals(
                endereco.Address,
                emailNormalizado,
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            throw new ArgumentException("Informe um e-mail válido.", nameof(email));
        }

        if (emailNormalizado.Length > 50)
            throw new ArgumentException(
                "O e-mail deve ter no máximo 50 caracteres.",
                nameof(email)
            );

        return new Cliente(nome.Trim(), emailNormalizado);
    }
}
