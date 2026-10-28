using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bushido_api.Migrations
{
    /// <inheritdoc />
    public partial class ModeloInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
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
                    faixa = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    peso_min = table.Column<double>(type: "double", nullable: true),
                    peso_max = table.Column<double>(type: "double", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                })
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
                    sexo_biologico = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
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
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categoria_evento",
                columns: table => new
                {
                    categoria_fk = table.Column<int>(type: "int", nullable: false),
                    evento_fk = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria_evento", x => new { x.categoria_fk, x.evento_fk });
                    table.ForeignKey(
                        name: "FK_categoria_evento_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_categoria_evento_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "katas",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    categoria_fk = table.Column<int>(type: "int", nullable: false),
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    chave = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_katas", x => x.id);
                    table.ForeignKey(
                        name: "FK_katas_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_katas_eventos_evento_fk",
                        column: x => x.evento_fk,
                        principalTable: "eventos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kumites",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    categoria_fk = table.Column<int>(type: "int", nullable: false),
                    evento_fk = table.Column<int>(type: "int", nullable: false),
                    tipo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    chave = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kumites", x => x.id);
                    table.ForeignKey(
                        name: "FK_kumites_categorias_categoria_fk",
                        column: x => x.categoria_fk,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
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
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateIndex(
                name: "IX_categoria_evento_evento_fk",
                table: "categoria_evento",
                column: "evento_fk");

            migrationBuilder.CreateIndex(
                name: "IX_evento_kohai_kohai_fk",
                table: "evento_kohai",
                column: "kohai_fk");

            migrationBuilder.CreateIndex(
                name: "IX_evento_venda_evento_fk",
                table: "evento_venda",
                column: "evento_fk");

            migrationBuilder.CreateIndex(
                name: "IX_katas_categoria_fk",
                table: "katas",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_katas_evento_fk",
                table: "katas",
                column: "evento_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kohais_categoria_fk",
                table: "kohais",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kumites_categoria_fk",
                table: "kumites",
                column: "categoria_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kumites_evento_fk",
                table: "kumites",
                column: "evento_fk");

            migrationBuilder.CreateIndex(
                name: "IX_pagamentos_venda_fk",
                table: "pagamentos",
                column: "venda_fk");

            migrationBuilder.CreateIndex(
                name: "IX_vendas_kohai_fk",
                table: "vendas",
                column: "kohai_fk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "categoria_evento");

            migrationBuilder.DropTable(
                name: "evento_kohai");

            migrationBuilder.DropTable(
                name: "evento_venda");

            migrationBuilder.DropTable(
                name: "katas");

            migrationBuilder.DropTable(
                name: "kumites");

            migrationBuilder.DropTable(
                name: "pagamentos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "eventos");

            migrationBuilder.DropTable(
                name: "vendas");

            migrationBuilder.DropTable(
                name: "kohais");

            migrationBuilder.DropTable(
                name: "categorias");
        }
    }
}
