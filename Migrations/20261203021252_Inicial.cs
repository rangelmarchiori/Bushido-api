using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Bushido_api.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "eventos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    data_termino = table.Column<DateOnly>(type: "date", nullable: false),
                    hora_inicio_previsto = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    hora_fim_previsto = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    tipo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    convidados = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eventos", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sexo_biologico",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sexo_biologico", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    senha_hash = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    role = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    idade = table.Column<int>(type: "int", nullable: false),
                    faixa = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    peso_min = table.Column<double>(type: "double", nullable: false),
                    peso_max = table.Column<double>(type: "double", nullable: false),
                    sexo_biologico_fk = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                    table.ForeignKey(
                        name: "FK_categorias_sexo_biologico_sexo_biologico_fk",
                        column: x => x.sexo_biologico_fk,
                        principalTable: "sexo_biologico",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categoria_evento",
                columns: table => new
                {
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    categoria_fk = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria_evento", x => new { x.evento_fk, x.categoria_fk });
                    table.ForeignKey(
                        name: "FK_categoria_evento_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_categoria_evento_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "chave_kata",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    categoria_fk = table.Column<int>(type: "int", nullable: false),
                    gerada_em = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_chave_kata", x => x.id);
                    table.ForeignKey(
                        name: "FK_chave_kata_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_chave_kata_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kohais",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_nascimento = table.Column<DateOnly>(type: "date", nullable: false),
                    faixa = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cpf = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    numero = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    dojo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    peso = table.Column<double>(type: "double", nullable: false),
                    altura = table.Column<double>(type: "double", nullable: false),
                    sexo_biologico_fk = table.Column<int>(type: "int", nullable: false),
                    categoria_fk = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kohais", x => x.id);
                    table.ForeignKey(
                        name: "FK_kohais_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_kohais_sexo_biologico_sexo_biologico_fk",
                        column: x => x.sexo_biologico_fk,
                        principalTable: "sexo_biologico",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kumites",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    categoria_fk = table.Column<int>(type: "int", nullable: false),
                    gerada_em = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kumites", x => x.id);
                    table.ForeignKey(
                        name: "FK_kumites_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_kumites_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "evento_kohai",
                columns: table => new
                {
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    kohai_fk = table.Column<int>(type: "int", nullable: false),
                    identificacao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evento_kohai", x => new { x.evento_fk, x.kohai_fk });
                    table.ForeignKey(
                        name: "FK_evento_kohai_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_evento_kohai_kohais_kohai_fk",
                        column: x => x.kohai_fk,
                        principalTable: "kohais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vendas",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    numero_pedido = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data_compra = table.Column<DateOnly>(type: "date", nullable: false),
                    data_prevista_recebimento = table.Column<DateOnly>(type: "date", nullable: true),
                    data_recebimento = table.Column<DateOnly>(type: "date", nullable: true),
                    hora_recebimento = table.Column<TimeOnly>(type: "time(6)", nullable: true),
                    codigo_referencia = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    categoria_venda = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    kohai_fk = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendas", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendas_kohais_kohai_fk",
                        column: x => x.kohai_fk,
                        principalTable: "kohais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "inscricao_categoria",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    kohai_fk = table.Column<int>(type: "int", nullable: false),
                    categoria_fk = table.Column<int>(type: "int", nullable: false),
                    data_inscricao = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inscricao_categoria", x => x.id);
                    table.ForeignKey(
                        name: "FK_inscricao_categoria_categoria_evento_evento_fk_categoria_fk",
                        columns: x => new { x.evento_fk, x.categoria_fk },
                        principalTable: "categoria_evento",
                        principalColumns: new[] { "evento_fk", "categoria_fk" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_inscricao_categoria_evento_kohai_evento_fk_kohai_fk",
                        columns: x => new { x.evento_fk, x.kohai_fk },
                        principalTable: "evento_kohai",
                        principalColumns: new[] { "evento_fk", "kohai_fk" },
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "evento_venda",
                columns: table => new
                {
                    venda_fk = table.Column<int>(type: "int", nullable: false),
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    quantidade_evento = table.Column<int>(type: "int", nullable: false),
                    valor_unitario = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    total = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    valor_desconto = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evento_venda", x => new { x.venda_fk, x.evento_fk });
                    table.ForeignKey(
                        name: "FK_evento_venda_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_evento_venda_vendas_venda_fk",
                        column: x => x.venda_fk,
                        principalTable: "vendas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pagamentos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tipo_pagamento = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor_pagar = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    condicao_pagamento = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    vencimento_pagamento = table.Column<DateOnly>(type: "date", nullable: false),
                    pago = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    venda_fk = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagamentos", x => x.id);
                    table.ForeignKey(
                        name: "FK_pagamentos_vendas_venda_fk",
                        column: x => x.venda_fk,
                        principalTable: "vendas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "luta_kata",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    chave_kata_fk = table.Column<int>(type: "int", nullable: false),
                    rodada = table.Column<int>(type: "int", nullable: false),
                    ordem = table.Column<int>(type: "int", nullable: false),
                    inscricao_a_fk = table.Column<int>(type: "int", nullable: true),
                    inscricao_b_fk = table.Column<int>(type: "int", nullable: true),
                    vencedor_lado = table.Column<string>(type: "char(1)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_luta_kata", x => x.id);
                    table.ForeignKey(
                        name: "FK_luta_kata_chave_kata_chave_kata_fk",
                        column: x => x.chave_kata_fk,
                        principalTable: "chave_kata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_luta_kata_inscricao_categoria_inscricao_a_fk",
                        column: x => x.inscricao_a_fk,
                        principalTable: "inscricao_categoria",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_luta_kata_inscricao_categoria_inscricao_b_fk",
                        column: x => x.inscricao_b_fk,
                        principalTable: "inscricao_categoria",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "luta_kumite",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    kumite_fk = table.Column<int>(type: "int", nullable: false),
                    rodada = table.Column<int>(type: "int", nullable: false),
                    ordem = table.Column<int>(type: "int", nullable: false),
                    inscricao_a_fk = table.Column<int>(type: "int", nullable: true),
                    inscricao_b_fk = table.Column<int>(type: "int", nullable: true),
                    vencedor_lado = table.Column<string>(type: "char(1)", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    placar_a = table.Column<int>(type: "int", nullable: true),
                    placar_b = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_luta_kumite", x => x.id);
                    table.ForeignKey(
                        name: "FK_luta_kumite_inscricao_categoria_inscricao_a_fk",
                        column: x => x.inscricao_a_fk,
                        principalTable: "inscricao_categoria",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_luta_kumite_inscricao_categoria_inscricao_b_fk",
                        column: x => x.inscricao_b_fk,
                        principalTable: "inscricao_categoria",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_luta_kumite_kumites_kumite_fk",
                        column: x => x.kumite_fk,
                        principalTable: "kumites",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "apresentacao_kata",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    luta_kata_fk = table.Column<int>(type: "int", nullable: false),
                    inscricao_fk = table.Column<int>(type: "int", nullable: false),
                    kata = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_apresentacao_kata", x => x.id);
                    table.ForeignKey(
                        name: "FK_apresentacao_kata_inscricao_categoria_inscricao_fk",
                        column: x => x.inscricao_fk,
                        principalTable: "inscricao_categoria",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_apresentacao_kata_luta_kata_luta_kata_fk",
                        column: x => x.luta_kata_fk,
                        principalTable: "luta_kata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "nota_kata",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    apresentacao_fk = table.Column<int>(type: "int", nullable: false),
                    juiz = table.Column<int>(type: "int", nullable: false),
                    nota = table.Column<decimal>(type: "decimal(3,1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nota_kata", x => x.id);
                    table.ForeignKey(
                        name: "FK_nota_kata_apresentacao_kata_apresentacao_fk",
                        column: x => x.apresentacao_fk,
                        principalTable: "apresentacao_kata",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "sexo_biologico",
                columns: new[] { "id", "nome" },
                values: new object[,]
                {
                    { 1, "Masculino" },
                    { 2, "Feminino" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_apresentacao_kata_inscricao_fk",
                table: "apresentacao_kata",
                column: "inscricao_fk");

            migrationBuilder.CreateIndex(
                name: "IX_apresentacao_kata_luta_kata_fk_inscricao_fk",
                table: "apresentacao_kata",
                columns: new[] { "luta_kata_fk", "inscricao_fk" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_categoria_evento_categoria_fk",
                table: "categoria_evento",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_categorias_idade_faixa_sexo_biologico_fk_peso_min_peso_max",
                table: "categorias",
                columns: new[] { "idade", "faixa", "sexo_biologico_fk", "peso_min", "peso_max" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_categorias_sexo_biologico_fk",
                table: "categorias",
                column: "sexo_biologico_fk");

            migrationBuilder.CreateIndex(
                name: "IX_chave_kata_categoria_fk",
                table: "chave_kata",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_chave_kata_evento_fk_categoria_fk",
                table: "chave_kata",
                columns: new[] { "evento_fk", "categoria_fk" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_evento_kohai_kohai_fk",
                table: "evento_kohai",
                column: "kohai_fk");

            migrationBuilder.CreateIndex(
                name: "IX_evento_venda_evento_fk",
                table: "evento_venda",
                column: "evento_fk");

            migrationBuilder.CreateIndex(
                name: "IX_inscricao_categoria_evento_fk_categoria_fk",
                table: "inscricao_categoria",
                columns: new[] { "evento_fk", "categoria_fk" });

            migrationBuilder.CreateIndex(
                name: "IX_inscricao_categoria_evento_fk_kohai_fk_categoria_fk",
                table: "inscricao_categoria",
                columns: new[] { "evento_fk", "kohai_fk", "categoria_fk" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_kohais_categoria_fk",
                table: "kohais",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kohais_sexo_biologico_fk",
                table: "kohais",
                column: "sexo_biologico_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kumites_categoria_fk",
                table: "kumites",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kumites_evento_fk_categoria_fk",
                table: "kumites",
                columns: new[] { "evento_fk", "categoria_fk" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_luta_kata_chave_kata_fk_rodada_ordem",
                table: "luta_kata",
                columns: new[] { "chave_kata_fk", "rodada", "ordem" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_luta_kata_inscricao_a_fk",
                table: "luta_kata",
                column: "inscricao_a_fk");

            migrationBuilder.CreateIndex(
                name: "IX_luta_kata_inscricao_b_fk",
                table: "luta_kata",
                column: "inscricao_b_fk");

            migrationBuilder.CreateIndex(
                name: "IX_luta_kumite_inscricao_a_fk",
                table: "luta_kumite",
                column: "inscricao_a_fk");

            migrationBuilder.CreateIndex(
                name: "IX_luta_kumite_inscricao_b_fk",
                table: "luta_kumite",
                column: "inscricao_b_fk");

            migrationBuilder.CreateIndex(
                name: "IX_luta_kumite_kumite_fk_rodada_ordem",
                table: "luta_kumite",
                columns: new[] { "kumite_fk", "rodada", "ordem" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_nota_kata_apresentacao_fk_juiz",
                table: "nota_kata",
                columns: new[] { "apresentacao_fk", "juiz" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_venda_fk",
                table: "pagamentos",
                column: "venda_fk");

            migrationBuilder.CreateIndex(
                name: "IX_sexo_biologico_nome",
                table: "sexo_biologico",
                column: "nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vendas_kohai_fk",
                table: "vendas",
                column: "kohai_fk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "evento_venda");

            migrationBuilder.DropTable(
                name: "luta_kumite");

            migrationBuilder.DropTable(
                name: "nota_kata");

            migrationBuilder.DropTable(
                name: "pagamentos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "kumites");

            migrationBuilder.DropTable(
                name: "apresentacao_kata");

            migrationBuilder.DropTable(
                name: "vendas");

            migrationBuilder.DropTable(
                name: "luta_kata");

            migrationBuilder.DropTable(
                name: "chave_kata");

            migrationBuilder.DropTable(
                name: "inscricao_categoria");

            migrationBuilder.DropTable(
                name: "categoria_evento");

            migrationBuilder.DropTable(
                name: "evento_kohai");

            migrationBuilder.DropTable(
                name: "eventos");

            migrationBuilder.DropTable(
                name: "kohais");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "sexo_biologico");
        }
    }
}
