using Clientes.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Produtos.Domain.Entidades;

namespace Clientes.Infrastructure.Persistence;

public sealed class ClientesDbContext : DbContext
{
    public ClientesDbContext(
        DbContextOptions<ClientesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<Produto> Produtos => Set<Produto>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public DbSet<PedidoItem> PedidoItens => Set<PedidoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CLIENTES
        var cliente = modelBuilder.Entity<Cliente>();

        cliente.ToTable("Clientes");
        cliente.HasKey(x => x.Id);

        cliente.Property(x => x.Nome)
            .HasMaxLength(150)
            .IsRequired();

        cliente.Property(x => x.Email)
            .HasMaxLength(200)
            .IsRequired();

        cliente.HasIndex(x => x.Email)
            .IsUnique();

        // PRODUTOS
        var produto = modelBuilder.Entity<Produto>();

        produto.ToTable("Produtos");
        produto.HasKey(x => x.Id);

        produto.Property(x => x.Codigo)
            .HasMaxLength(50)
            .IsRequired();

        produto.Property(x => x.Descricao)
            .HasMaxLength(200)
            .IsRequired();

        produto.Property(x => x.Unidade)
            .HasMaxLength(10)
            .IsRequired();

        produto.Property(x => x.PrecoCusto)
            .HasPrecision(18, 2);

        produto.Property(x => x.PrecoVenda)
            .HasPrecision(18, 2);

        produto.Property(x => x.EstoqueAtual)
            .HasPrecision(18, 3);

        produto.Property(x => x.EstoqueMinimo)
            .HasPrecision(18, 3);

        produto.HasIndex(x => x.Codigo)
            .IsUnique();

        // PEDIDOS
        var pedido = modelBuilder.Entity<Pedido>();

        pedido.ToTable("Pedidos");
        pedido.HasKey(p => p.Id);

        pedido.Property(x => x.NumeroPedido)
            .ValueGeneratedOnAdd();

        pedido.Property(x => x.Status)
            .HasConversion<byte>();

        pedido.Property(x => x.ValorTotal)
            .HasPrecision(18, 2);

        pedido.Property(x => x.ValorAtendido)
            .HasPrecision(18, 2);

        pedido.Property(x => x.UsuarioCadastro)
            .HasMaxLength(100)
            .IsRequired();

        pedido.Property(x => x.Observacao)
            .HasMaxLength(1000);

        pedido.Property(x => x.MotivoCancelamento)
            .HasMaxLength(500);

        pedido.HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(x => x.IdCliente)
            .OnDelete(DeleteBehavior.Restrict);

        pedido.HasMany(x => x.Itens)
            .WithOne()
            .HasForeignKey(x => x.IdPedido)
            .OnDelete(DeleteBehavior.Cascade);

        pedido.Navigation(x => x.Itens)
              .HasField("_itens")
              .UsePropertyAccessMode(PropertyAccessMode.Field);

        // PEDIDO ITENS
        var item = modelBuilder.Entity<PedidoItem>();

        item.ToTable("PedidoItens");
        item.HasKey(i => i.Id);

        item.Ignore(x => x.ValorTotal);
        // item.Ignore(x => x.IdPedido);

        item.Property(x => x.IdPedido)
            .HasColumnName("IdPedido");

        item.Property(x => x.CodigoProduto)
            .HasColumnType("varchar(50)")
            .IsRequired();

        item.Property(x => x.Descricao)
            .HasMaxLength(200)
            .IsRequired();

        item.Property(x => x.Quantidade)
            .HasPrecision(18, 3);

        item.Property(x => x.QuantidadeAtendida)
            .HasPrecision(18, 3);

        item.Property(x => x.ValorUnitario)
            .HasPrecision(18, 2);

        item.HasOne<Produto>()
            .WithMany()
            .HasForeignKey(x => x.IdProduto)
            .OnDelete(DeleteBehavior.Restrict);
    }
}