using Clientes.Domain.Interfaces;
using Clientes.Application.Clientes.CriarCliente;
using Clientes.Domain.Entidades;
using Moq;
using Xunit;

namespace Clientes.Tests;

public sealed class CriarClienteHandlerTests
{
    [Fact]
    public async Task Deve_criar_cliente_quando_dados_sao_validos()
    {
        var repository = new Mock<IClienteRepository>();
        repository
            .Setup(x => x.ExistePorEmailAsync("ana@exemplo.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new CriarClienteHandler(repository.Object);

        var response = await handler.HandleAsync(
            new CriarClienteRequest(" Ana ", "ANA@EXEMPLO.COM"),
            CancellationToken.None
        );

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("Ana", response.Nome);
        Assert.Equal("ana@exemplo.com", response.Email);

        repository.Verify(
            x =>
                x.AdicionarAsync(
                    It.Is<Cliente>(cliente =>
                        cliente.Nome == "Ana" && cliente.Email == "ana@exemplo.com"
                    ),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task Nao_deve_criar_cliente_quando_email_ja_existe()
    {
        var repository = new Mock<IClienteRepository>();
        repository
            .Setup(x => x.ExistePorEmailAsync("ana@exemplo.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CriarClienteHandler(repository.Object);

        await Assert.ThrowsAsync<ClienteJaCadastradoException>(() =>
            handler.HandleAsync(
                new CriarClienteRequest("Ana", "ana@exemplo.com"),
                CancellationToken.None
            )
        );

        repository.Verify(
            x => x.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Deve_rejeitar_nome_vazio()
    {
        var repository = new Mock<IClienteRepository>();
        var handler = new CriarClienteHandler(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.HandleAsync(
                new CriarClienteRequest(" ", "ana@exemplo.com"),
                CancellationToken.None
            )
        );

        repository.Verify(
            x => x.ExistePorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }
}
