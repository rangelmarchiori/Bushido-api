using System;
using Bushido.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Bushido_api.Migrations
{
    [DbContext(typeof(BushidoDbContext))]
    partial class BushidoDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 64);

            MySqlModelBuilderExtensions.AutoIncrementColumns(modelBuilder);

            modelBuilder.Entity("Bushido.Entities.ApresentacaoKata", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("InscricaoId")
                        .HasColumnType("int")
                        .HasColumnName("inscricao_fk");

                    b.Property<string>("Kata")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("kata");

                    b.Property<int>("LutaKataId")
                        .HasColumnType("int")
                        .HasColumnName("luta_kata_fk");

                    b.HasKey("Id");

                    b.HasIndex("InscricaoId");

                    b.HasIndex("LutaKataId", "InscricaoId")
                        .IsUnique();

                    b.ToTable("apresentacao_kata");
                });

            modelBuilder.Entity("Bushido.Entities.Categoria", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Faixa")
                        .IsRequired()
                        .HasColumnType("varchar(255)")
                        .HasColumnName("faixa");

                    b.Property<int>("Idade")
                        .HasColumnType("int")
                        .HasColumnName("idade");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("nome");

                    b.Property<double>("PesoMax")
                        .HasColumnType("double")
                        .HasColumnName("peso_max");

                    b.Property<double>("PesoMin")
                        .HasColumnType("double")
                        .HasColumnName("peso_min");

                    b.Property<int>("SexoId")
                        .HasColumnType("int")
                        .HasColumnName("sexo_biologico_fk");

                    b.HasKey("Id");

                    b.HasIndex("SexoId");

                    b.HasIndex("Idade", "Faixa", "SexoId", "PesoMin", "PesoMax")
                        .IsUnique();

                    b.ToTable("categorias");
                });

            modelBuilder.Entity("Bushido.Entities.CategoriaEvento", b =>
                {
                    b.Property<int>("EventoId")
                        .HasColumnType("int")
                        .HasColumnName("evento_fk");

                    b.Property<int>("CategoriaId")
                        .HasColumnType("int")
                        .HasColumnName("categoria_fk");

                    b.HasKey("EventoId", "CategoriaId");

                    b.HasIndex("CategoriaId");

                    b.ToTable("categoria_evento");
                });

            modelBuilder.Entity("Bushido.Entities.ChaveKata", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("CategoriaId")
                        .HasColumnType("int")
                        .HasColumnName("categoria_fk");

                    b.Property<int>("EventoId")
                        .HasColumnType("int")
                        .HasColumnName("evento_fk");

                    b.Property<DateTime>("GeradaEm")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("gerada_em");

                    b.HasKey("Id");

                    b.HasIndex("CategoriaId");

                    b.HasIndex("EventoId", "CategoriaId")
                        .IsUnique();

                    b.ToTable("chave_kata");
                });

            modelBuilder.Entity("Bushido.Entities.Evento", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Convidados")
                        .HasColumnType("longtext")
                        .HasColumnName("convidados");

                    b.Property<DateOnly>("DataInicio")
                        .HasColumnType("date")
                        .HasColumnName("data_inicio");

                    b.Property<DateOnly>("DataTermino")
                        .HasColumnType("date")
                        .HasColumnName("data_termino");

                    b.Property<TimeOnly>("HoraFimPrevisto")
                        .HasColumnType("time(6)")
                        .HasColumnName("hora_fim_previsto");

                    b.Property<TimeOnly>("HoraInicioPrevisto")
                        .HasColumnType("time(6)")
                        .HasColumnName("hora_inicio_previsto");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("nome");

                    b.Property<string>("Tipo")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("tipo");

                    b.Property<decimal>("Valor")
                        .HasColumnType("decimal(65,30)")
                        .HasColumnName("valor");

                    b.HasKey("Id");

                    b.ToTable("eventos");
                });

            modelBuilder.Entity("Bushido.Entities.EventoKohai", b =>
                {
                    b.Property<int>("EventoId")
                        .HasColumnType("int")
                        .HasColumnName("evento_fk");

                    b.Property<int>("KohaiId")
                        .HasColumnType("int")
                        .HasColumnName("kohai_fk");

                    b.Property<string>("Identificacao")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("identificacao");

                    b.Property<bool>("Status")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("status");

                    b.HasKey("EventoId", "KohaiId");

                    b.HasIndex("KohaiId");

                    b.ToTable("evento_kohai");
                });

            modelBuilder.Entity("Bushido.Entities.EventoVenda", b =>
                {
                    b.Property<int>("VendaId")
                        .HasColumnType("int")
                        .HasColumnName("venda_fk");

                    b.Property<int>("EventoId")
                        .HasColumnType("int")
                        .HasColumnName("evento_fk");

                    b.Property<int>("QuantidadeEvento")
                        .HasColumnType("int")
                        .HasColumnName("quantidade_evento");

                    b.Property<decimal>("Total")
                        .HasColumnType("decimal(65,30)")
                        .HasColumnName("total");

                    b.Property<decimal>("ValorDesconto")
                        .HasColumnType("decimal(65,30)")
                        .HasColumnName("valor_desconto");

                    b.Property<decimal>("ValorUnitario")
                        .HasColumnType("decimal(65,30)")
                        .HasColumnName("valor_unitario");

                    b.HasKey("VendaId", "EventoId");

                    b.HasIndex("EventoId");

                    b.ToTable("evento_venda");
                });

            modelBuilder.Entity("Bushido.Entities.InscricaoCategoria", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("CategoriaId")
                        .HasColumnType("int")
                        .HasColumnName("categoria_fk");

                    b.Property<DateTime>("DataInscricao")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("data_inscricao");

                    b.Property<int>("EventoId")
                        .HasColumnType("int")
                        .HasColumnName("evento_fk");

                    b.Property<int>("KohaiId")
                        .HasColumnType("int")
                        .HasColumnName("kohai_fk");

                    b.HasKey("Id");

                    b.HasIndex("EventoId", "CategoriaId");

                    b.HasIndex("EventoId", "KohaiId", "CategoriaId")
                        .IsUnique();

                    b.ToTable("inscricao_categoria");
                });

            modelBuilder.Entity("Bushido.Entities.Kohai", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<double>("Altura")
                        .HasColumnType("double")
                        .HasColumnName("altura");

                    b.Property<int?>("CategoriaId")
                        .HasColumnType("int")
                        .HasColumnName("categoria_fk");

                    b.Property<string>("Cpf")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("cpf");

                    b.Property<DateOnly>("DataNascimento")
                        .HasColumnType("date")
                        .HasColumnName("data_nascimento");

                    b.Property<string>("Dojo")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("dojo");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("email");

                    b.Property<string>("Faixa")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("faixa");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("nome");

                    b.Property<string>("Numero")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("numero");

                    b.Property<double>("Peso")
                        .HasColumnType("double")
                        .HasColumnName("peso");

                    b.Property<int>("SexoId")
                        .HasColumnType("int")
                        .HasColumnName("sexo_biologico_fk");

                    b.HasKey("Id");

                    b.HasIndex("CategoriaId");

                    b.HasIndex("SexoId");

                    b.ToTable("kohais");
                });

            modelBuilder.Entity("Bushido.Entities.Kumite", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("CategoriaId")
                        .HasColumnType("int")
                        .HasColumnName("categoria_fk");

                    b.Property<int>("EventoId")
                        .HasColumnType("int")
                        .HasColumnName("evento_fk");

                    b.Property<DateTime>("GeradaEm")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("gerada_em");

                    b.HasKey("Id");

                    b.HasIndex("CategoriaId");

                    b.HasIndex("EventoId", "CategoriaId")
                        .IsUnique();

                    b.ToTable("kumites");
                });

            modelBuilder.Entity("Bushido.Entities.LutaKata", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("ChaveKataId")
                        .HasColumnType("int")
                        .HasColumnName("chave_kata_fk");

                    b.Property<int?>("InscricaoAId")
                        .HasColumnType("int")
                        .HasColumnName("inscricao_a_fk");

                    b.Property<int?>("InscricaoBId")
                        .HasColumnType("int")
                        .HasColumnName("inscricao_b_fk");

                    b.Property<int>("Ordem")
                        .HasColumnType("int")
                        .HasColumnName("ordem");

                    b.Property<int>("Rodada")
                        .HasColumnType("int")
                        .HasColumnName("rodada");

                    b.Property<int>("Status")
                        .HasColumnType("int")
                        .HasColumnName("status");

                    b.Property<string>("VencedorLado")
                        .HasColumnType("char(1)")
                        .HasColumnName("vencedor_lado");

                    b.HasKey("Id");

                    b.HasIndex("InscricaoAId");

                    b.HasIndex("InscricaoBId");

                    b.HasIndex("ChaveKataId", "Rodada", "Ordem")
                        .IsUnique();

                    b.ToTable("luta_kata");
                });

            modelBuilder.Entity("Bushido.Entities.LutaKumite", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int?>("InscricaoAId")
                        .HasColumnType("int")
                        .HasColumnName("inscricao_a_fk");

                    b.Property<int?>("InscricaoBId")
                        .HasColumnType("int")
                        .HasColumnName("inscricao_b_fk");

                    b.Property<int>("KumiteId")
                        .HasColumnType("int")
                        .HasColumnName("kumite_fk");

                    b.Property<int>("Ordem")
                        .HasColumnType("int")
                        .HasColumnName("ordem");

                    b.Property<int?>("PlacarA")
                        .HasColumnType("int")
                        .HasColumnName("placar_a");

                    b.Property<int?>("PlacarB")
                        .HasColumnType("int")
                        .HasColumnName("placar_b");

                    b.Property<int>("Rodada")
                        .HasColumnType("int")
                        .HasColumnName("rodada");

                    b.Property<int>("Status")
                        .HasColumnType("int")
                        .HasColumnName("status");

                    b.Property<string>("VencedorLado")
                        .HasColumnType("char(1)")
                        .HasColumnName("vencedor_lado");

                    b.HasKey("Id");

                    b.HasIndex("InscricaoAId");

                    b.HasIndex("InscricaoBId");

                    b.HasIndex("KumiteId", "Rodada", "Ordem")
                        .IsUnique();

                    b.ToTable("luta_kumite");
                });

            modelBuilder.Entity("Bushido.Entities.NotaKata", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("ApresentacaoId")
                        .HasColumnType("int")
                        .HasColumnName("apresentacao_fk");

                    b.Property<int>("Juiz")
                        .HasColumnType("int")
                        .HasColumnName("juiz");

                    b.Property<decimal>("Nota")
                        .HasColumnType("decimal(3,1)")
                        .HasColumnName("nota");

                    b.HasKey("Id");

                    b.HasIndex("ApresentacaoId", "Juiz")
                        .IsUnique();

                    b.ToTable("nota_kata");
                });

            modelBuilder.Entity("Bushido.Entities.Pagamento", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CondicaoPagamento")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("condicao_pagamento");

                    b.Property<bool>("Pago")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("pago");

                    b.Property<string>("TipoPagamento")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("tipo_pagamento");

                    b.Property<decimal>("ValorPagar")
                        .HasColumnType("decimal(65,30)")
                        .HasColumnName("valor_pagar");

                    b.Property<DateOnly>("VencimentoPagamento")
                        .HasColumnType("date")
                        .HasColumnName("vencimento_pagamento");

                    b.Property<int>("VendaId")
                        .HasColumnType("int")
                        .HasColumnName("venda_fk");

                    b.HasKey("Id");

                    b.HasIndex("VendaId");

                    b.ToTable("pagamentos");
                });

            modelBuilder.Entity("Bushido.Entities.Sexo", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("varchar(255)")
                        .HasColumnName("nome");

                    b.HasKey("Id");

                    b.HasIndex("Nome")
                        .IsUnique();

                    b.ToTable("sexo_biologico");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Nome = "Masculino"
                        },
                        new
                        {
                            Id = 2,
                            Nome = "Feminino"
                        });
                });

            modelBuilder.Entity("Bushido.Entities.Usuario", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("email");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("nome");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("role");

                    b.Property<string>("SenhaHash")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("senha_hash");

                    b.HasKey("Id");

                    b.ToTable("usuarios");
                });

            modelBuilder.Entity("Bushido.Entities.Venda", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CategoriaVenda")
                        .HasColumnType("longtext")
                        .HasColumnName("categoria_venda");

                    b.Property<string>("CodigoReferencia")
                        .HasColumnType("longtext")
                        .HasColumnName("codigo_referencia");

                    b.Property<DateOnly>("DataCompra")
                        .HasColumnType("date")
                        .HasColumnName("data_compra");

                    b.Property<DateOnly?>("DataPrevistaRecebimento")
                        .HasColumnType("date")
                        .HasColumnName("data_prevista_recebimento");

                    b.Property<DateOnly?>("DataRecebimento")
                        .HasColumnType("date")
                        .HasColumnName("data_recebimento");

                    b.Property<TimeOnly?>("HoraRecebimento")
                        .HasColumnType("time(6)")
                        .HasColumnName("hora_recebimento");

                    b.Property<int>("KohaiId")
                        .HasColumnType("int")
                        .HasColumnName("kohai_fk");

                    b.Property<string>("NumeroPedido")
                        .IsRequired()
                        .HasColumnType("longtext")
                        .HasColumnName("numero_pedido");

                    b.Property<string>("Observacao")
                        .HasColumnType("longtext")
                        .HasColumnName("observacao");

                    b.HasKey("Id");

                    b.HasIndex("KohaiId");

                    b.ToTable("vendas");
                });

            modelBuilder.Entity("Bushido.Entities.ApresentacaoKata", b =>
                {
                    b.HasOne("Bushido.Entities.InscricaoCategoria", "Inscricao")
                        .WithMany()
                        .HasForeignKey("InscricaoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.LutaKata", "LutaKata")
                        .WithMany("Apresentacoes")
                        .HasForeignKey("LutaKataId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Inscricao");

                    b.Navigation("LutaKata");
                });

            modelBuilder.Entity("Bushido.Entities.Categoria", b =>
                {
                    b.HasOne("Bushido.Entities.Sexo", "Sexo")
                        .WithMany("Categorias")
                        .HasForeignKey("SexoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Sexo");
                });

            modelBuilder.Entity("Bushido.Entities.CategoriaEvento", b =>
                {
                    b.HasOne("Bushido.Entities.Categoria", "Categoria")
                        .WithMany("CategoriaEventos")
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.Evento", "Evento")
                        .WithMany("CategoriaEventos")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Categoria");

                    b.Navigation("Evento");
                });

            modelBuilder.Entity("Bushido.Entities.ChaveKata", b =>
                {
                    b.HasOne("Bushido.Entities.Categoria", "Categoria")
                        .WithMany("ChavesKata")
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.Evento", "Evento")
                        .WithMany("ChavesKata")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Categoria");

                    b.Navigation("Evento");
                });

            modelBuilder.Entity("Bushido.Entities.EventoKohai", b =>
                {
                    b.HasOne("Bushido.Entities.Evento", "Evento")
                        .WithMany("EventoKohais")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.Kohai", "Kohai")
                        .WithMany("EventoKohais")
                        .HasForeignKey("KohaiId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Evento");

                    b.Navigation("Kohai");
                });

            modelBuilder.Entity("Bushido.Entities.EventoVenda", b =>
                {
                    b.HasOne("Bushido.Entities.Evento", "Evento")
                        .WithMany("EventoVendas")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.Venda", "Venda")
                        .WithMany("EventoVendas")
                        .HasForeignKey("VendaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Evento");

                    b.Navigation("Venda");
                });

            modelBuilder.Entity("Bushido.Entities.InscricaoCategoria", b =>
                {
                    b.HasOne("Bushido.Entities.CategoriaEvento", "CategoriaEvento")
                        .WithMany("Inscricoes")
                        .HasForeignKey("EventoId", "CategoriaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.EventoKohai", "EventoKohai")
                        .WithMany("Inscricoes")
                        .HasForeignKey("EventoId", "KohaiId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("CategoriaEvento");

                    b.Navigation("EventoKohai");
                });

            modelBuilder.Entity("Bushido.Entities.Kohai", b =>
                {
                    b.HasOne("Bushido.Entities.Categoria", "Categoria")
                        .WithMany()
                        .HasForeignKey("CategoriaId");

                    b.HasOne("Bushido.Entities.Sexo", "Sexo")
                        .WithMany("Kohais")
                        .HasForeignKey("SexoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Categoria");

                    b.Navigation("Sexo");
                });

            modelBuilder.Entity("Bushido.Entities.Kumite", b =>
                {
                    b.HasOne("Bushido.Entities.Categoria", "Categoria")
                        .WithMany("Kumites")
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.Evento", "Evento")
                        .WithMany("Kumites")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Categoria");

                    b.Navigation("Evento");
                });

            modelBuilder.Entity("Bushido.Entities.LutaKata", b =>
                {
                    b.HasOne("Bushido.Entities.ChaveKata", "ChaveKata")
                        .WithMany("Lutas")
                        .HasForeignKey("ChaveKataId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Bushido.Entities.InscricaoCategoria", "InscricaoA")
                        .WithMany()
                        .HasForeignKey("InscricaoAId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Bushido.Entities.InscricaoCategoria", "InscricaoB")
                        .WithMany()
                        .HasForeignKey("InscricaoBId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("ChaveKata");

                    b.Navigation("InscricaoA");

                    b.Navigation("InscricaoB");
                });

            modelBuilder.Entity("Bushido.Entities.LutaKumite", b =>
                {
                    b.HasOne("Bushido.Entities.InscricaoCategoria", "InscricaoA")
                        .WithMany()
                        .HasForeignKey("InscricaoAId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Bushido.Entities.InscricaoCategoria", "InscricaoB")
                        .WithMany()
                        .HasForeignKey("InscricaoBId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Bushido.Entities.Kumite", "Kumite")
                        .WithMany("Lutas")
                        .HasForeignKey("KumiteId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("InscricaoA");

                    b.Navigation("InscricaoB");

                    b.Navigation("Kumite");
                });

            modelBuilder.Entity("Bushido.Entities.NotaKata", b =>
                {
                    b.HasOne("Bushido.Entities.ApresentacaoKata", "Apresentacao")
                        .WithMany("Notas")
                        .HasForeignKey("ApresentacaoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Apresentacao");
                });

            modelBuilder.Entity("Bushido.Entities.Pagamento", b =>
                {
                    b.HasOne("Bushido.Entities.Venda", "Venda")
                        .WithMany("Pagamentos")
                        .HasForeignKey("VendaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Venda");
                });

            modelBuilder.Entity("Bushido.Entities.Venda", b =>
                {
                    b.HasOne("Bushido.Entities.Kohai", "Kohai")
                        .WithMany("Vendas")
                        .HasForeignKey("KohaiId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Kohai");
                });

            modelBuilder.Entity("Bushido.Entities.ApresentacaoKata", b =>
                {
                    b.Navigation("Notas");
                });

            modelBuilder.Entity("Bushido.Entities.Categoria", b =>
                {
                    b.Navigation("CategoriaEventos");

                    b.Navigation("ChavesKata");

                    b.Navigation("Kumites");
                });

            modelBuilder.Entity("Bushido.Entities.CategoriaEvento", b =>
                {
                    b.Navigation("Inscricoes");
                });

            modelBuilder.Entity("Bushido.Entities.ChaveKata", b =>
                {
                    b.Navigation("Lutas");
                });

            modelBuilder.Entity("Bushido.Entities.Evento", b =>
                {
                    b.Navigation("CategoriaEventos");

                    b.Navigation("ChavesKata");

                    b.Navigation("EventoKohais");

                    b.Navigation("EventoVendas");

                    b.Navigation("Kumites");
                });

            modelBuilder.Entity("Bushido.Entities.EventoKohai", b =>
                {
                    b.Navigation("Inscricoes");
                });

            modelBuilder.Entity("Bushido.Entities.Kohai", b =>
                {
                    b.Navigation("EventoKohais");

                    b.Navigation("Vendas");
                });

            modelBuilder.Entity("Bushido.Entities.Kumite", b =>
                {
                    b.Navigation("Lutas");
                });

            modelBuilder.Entity("Bushido.Entities.LutaKata", b =>
                {
                    b.Navigation("Apresentacoes");
                });

            modelBuilder.Entity("Bushido.Entities.Sexo", b =>
                {
                    b.Navigation("Categorias");

                    b.Navigation("Kohais");
                });

            modelBuilder.Entity("Bushido.Entities.Venda", b =>
                {
                    b.Navigation("EventoVendas");

                    b.Navigation("Pagamentos");
                });
#pragma warning restore 612, 618
        }
    }
}
