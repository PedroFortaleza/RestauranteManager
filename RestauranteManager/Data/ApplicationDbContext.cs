using Microsoft.EntityFrameworkCore;
using RestauranteManager.Models;

namespace RestauranteManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<ItemCardapio> ItensCardapio { get; set; }
        public DbSet<Ingrediente> Ingredientes { get; set; }
        public DbSet<ItemIngrediente> ItensIngredientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Mesa> Mesas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relacionamentos
            modelBuilder.Entity<ItemIngrediente>()
                .HasKey(ii => new { ii.Id });

            modelBuilder.Entity<ItemIngrediente>()
                .HasOne(ii => ii.ItemCardapio)
                .WithMany(ic => ic.Ingredientes)
                .HasForeignKey(ii => ii.ItemCardapioId);

            modelBuilder.Entity<ItemIngrediente>()
                .HasOne(ii => ii.Ingrediente)
                .WithMany(i => i.ItensCardapio)
                .HasForeignKey(ii => ii.IngredienteId);

            modelBuilder.Entity<ItemPedido>()
                .HasOne(ip => ip.Pedido)
                .WithMany(p => p.ItensPedido)
                .HasForeignKey(ip => ip.PedidoId);

            modelBuilder.Entity<ItemPedido>()
                .HasOne(ip => ip.ItemCardapio)
                .WithMany(ic => ic.ItensPedido)
                .HasForeignKey(ip => ip.ItemCardapioId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Mesa)
                .WithMany(m => m.Reservas)
                .HasForeignKey(r => r.MesaId);
        }
    }
}