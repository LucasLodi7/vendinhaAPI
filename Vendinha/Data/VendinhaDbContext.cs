using Microsoft.EntityFrameworkCore;
using Vendinha.Models;

namespace Vendinha.Data
{
    public class VendinhaDbContext : DbContext
    {
        public VendinhaDbContext(
            DbContextOptions<VendinhaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes => Set<Cliente>();

        public DbSet<Divida> Dividas => Set<Divida>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            var modelCliente =
                modelBuilder.Entity<Cliente>();

            modelCliente.ToTable("clientes");

            modelCliente.HasKey(c => c.Id);

            modelCliente.HasIndex(c => c.CPF)
                .IsUnique();

            var modelDivida =
                modelBuilder.Entity<Divida>();

            modelDivida.ToTable("dividas");

            modelDivida.HasKey(d => d.Id);

            modelDivida.HasOne(d => d.Cliente)
                .WithMany(c => c.Dividas)
                .HasForeignKey(d => d.ClienteId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
