using Clientes.Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Clientes.Infrastructure.Persistence;

public sealed class ClientesDbContext : DbContext
{
    public ClientesDbContext(DbContextOptions<ClientesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var cliente = modelBuilder.Entity<Cliente>();

        cliente.ToTable("Clientes");
        cliente.HasKey(x => x.Id);

        cliente.Property(x => x.Nome)
            .HasMaxLength(150)
            .IsRequired();

        cliente.Property(x => x.Email)
            .HasMaxLength(200)
            .IsRequired();

        // A restrição única protege também contra cadastros simultâneos.
        cliente.HasIndex(x => x.Email)
            .IsUnique();
    }
}
