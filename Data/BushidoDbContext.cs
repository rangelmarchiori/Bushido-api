using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Data
{
    public class BushidoDbContext(DbContextOptions<BushidoDbContext> options) : DbContext(options)
    {
        public DbSet<Kohai> Kohais { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Kumite> Kumites { get; set; }
        public DbSet<Kata> Katas { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<Venda> Vendas { get; set; }
        public DbSet<CategoriaEvento> CategoriaEventos { get; set; }
        public DbSet<EventoVenda> EventoVendas { get; set; }
        public DbSet<EventoKohai> EventoKohais { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

	    modelBuilder.Entity<EventoKohai>(entity =>
	    {
		entity.HasKey(e => new { e.EventoId, e.KohaiId });

		entity.HasOne(e => e.Evento).WithMany(ev => ev.EventoKohais)
		    .HasForeignKey(e => e.EventoId).OnDelete(DeleteBehavior.Cascade);

		entity.HasOne(e => e.Kohai).WithMany(k => k.EventoKohais)
		    .HasForeignKey(e => e.KohaiId).OnDelete(DeleteBehavior.Restrict);
	    });

	    modelBuilder.Entity<CategoriaEvento>(entity =>
	    {
		entity.HasKey(e => new { e.EventoId, e.CategoriaId });

		entity.HasOne(e => e.Evento).WithMany(ev => ev.CategoriaEventos)
		    .HasForeignKey(e => e.EventoId).OnDelete(DeleteBehavior.Cascade);

		entity.HasOne(e => e.Categoria).WithMany(c => c.CategoriaEventos)
		    .HasForeignKey(e => e.CategoriaId).OnDelete(DeleteBehavior.Restrict);
	    });

	    modelBuilder.Entity<InscricaoCategoria>(entity =>
	    {
		entity.HasKey(e => new { e.EventoId, e.KohaiId, e.CategoriaId });

		entity.HasOne(e => e.EventoKohai)
		    .WithMany(ek => ek.Inscricoes)
		    .HasForeignKey(e => new { e.EventoId, e.KohaiId })
		    .OnDelete(DeleteBehavior.Cascade);

		entity.HasOne(e => e.CategoriaEvento)
		    .WithMany(ce => ce.Inscricoes)
		    .HasForeignKey(e => new { e.EventoId, e.CategoriaId })
		    .OnDelete(DeleteBehavior.Restrict);
	    });

	    modelBuilder.Entity<Sexo>(entity =>
	    {
		entity.HasKey(e => e.Id);
		entity.HasIndex(e => e.Nome).IsUnique();

		entity.HasData(
		    new Sexo { Id = 1, Nome = "Masculino" },
		    new Sexo { Id = 2, Nome = "Feminino" });
	    });


            modelBuilder.Entity<EventoVenda>()
                .HasOne(x => x.Venda).WithMany(x => x.EventoVendas)
                .HasForeignKey(x => x.VendaId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EventoVenda>()
                .HasOne(x => x.Evento).WithMany(x => x.EventoVendas)
                .HasForeignKey(x => x.EventoId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venda>()
                .HasOne(x => x.Kohai).WithMany(x => x.Vendas)
                .HasForeignKey(x => x.KohaiId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pagamento>()
                .HasOne(x => x.Venda).WithMany(x => x.Pagamentos)
                .HasForeignKey(x => x.VendaId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
