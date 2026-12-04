using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Data
{
    public class BushidoDbContext(DbContextOptions<BushidoDbContext> options) : DbContext(options)
    {
	public DbSet<Kohai> Kohais { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Sexo> Sexos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<CategoriaEvento> CategoriaEventos { get; set; }
        public DbSet<EventoKohai> EventoKohais { get; set; }
        public DbSet<InscricaoCategoria> Inscricoes { get; set; }
        public DbSet<Kumite> Kumites { get; set; }
        public DbSet<LutaKumite> LutasKumite { get; set; }
        public DbSet<ChaveKata> ChavesKata { get; set; }
        public DbSet<LutaKata> LutasKata { get; set; }
        public DbSet<ApresentacaoKata> ApresentacoesKata { get; set; }
        public DbSet<NotaKata> NotasKata { get; set; }
        public DbSet<Venda> Vendas { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }
        public DbSet<EventoVenda> EventoVendas { get; set; }
	

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

	    modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasOne(c => c.Sexo).WithMany(s => s.Categorias)
		    .HasForeignKey(c => c.SexoId).OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(c => new { c.Idade, c.Faixa, c.SexoId, c.PesoMin, c.PesoMax })
		    .IsUnique();
            });

	    modelBuilder.Entity<Kohai>(entity =>
            {
                entity.HasOne(k => k.Sexo).WithMany(s => s.Kohais)
		    .HasForeignKey(k => k.SexoId).OnDelete(DeleteBehavior.Restrict);
            });

	    modelBuilder.Entity<Kumite>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.EventoId, e.CategoriaId }).IsUnique();

                entity.HasOne(k => k.Evento).WithMany(e => e.Kumites)
		    .HasForeignKey(k => k.EventoId).OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(k => k.Categoria).WithMany(c => c.Kumites)
		    .HasForeignKey(k => k.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            });
	    
	    modelBuilder.Entity<LutaKumite>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.KumiteId, e.Rodada, e.Ordem }).IsUnique();

                entity.HasOne(e => e.Kumite).WithMany(k => k.Lutas)
		    .HasForeignKey(e => e.KumiteId).OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.InscricaoA).WithMany()
		    .HasForeignKey(e => e.InscricaoAId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.InscricaoB).WithMany()
		    .HasForeignKey(e => e.InscricaoBId).OnDelete(DeleteBehavior.Restrict);
            });

	    modelBuilder.Entity<ChaveKata>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.EventoId, e.CategoriaId }).IsUnique();

                entity.HasOne(k => k.Evento).WithMany(e => e.ChavesKata)
		    .HasForeignKey(k => k.EventoId).OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(k => k.Categoria).WithMany(c => c.ChavesKata)
		    .HasForeignKey(k => k.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<LutaKata>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.ChaveKataId, e.Rodada, e.Ordem }).IsUnique();

                entity.HasOne(e => e.ChaveKata).WithMany(k => k.Lutas)
		    .HasForeignKey(e => e.ChaveKataId).OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.InscricaoA).WithMany()
		    .HasForeignKey(e => e.InscricaoAId).OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.InscricaoB).WithMany()
		    .HasForeignKey(e => e.InscricaoBId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<ApresentacaoKata>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.LutaKataId, e.InscricaoId }).IsUnique();

                entity.HasOne(e => e.LutaKata).WithMany(l => l.Apresentacoes)
		    .HasForeignKey(e => e.LutaKataId).OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Inscricao).WithMany()
		    .HasForeignKey(e => e.InscricaoId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<NotaKata>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.ApresentacaoId, e.Juiz }).IsUnique();

                entity.HasOne(e => e.Apresentacao).WithMany(a => a.Notas)
		    .HasForeignKey(e => e.ApresentacaoId).OnDelete(DeleteBehavior.Cascade);
            });
	    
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
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.EventoId, e.KohaiId, e.CategoriaId }).IsUnique();

                entity.HasOne(e => e.EventoKohai).WithMany(ek => ek.Inscricoes)
		    .HasForeignKey(e => new { e.EventoId, e.KohaiId })
		    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.CategoriaEvento).WithMany(ce => ce.Inscricoes)
		    .HasForeignKey(e => new { e.EventoId, e.CategoriaId })
		    .OnDelete(DeleteBehavior.Cascade);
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
