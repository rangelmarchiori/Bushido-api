using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bushido_api.Migrations
{
    /// <inheritdoc />
    public partial class AjusteKumite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "chave",
                table: "kumites");

            migrationBuilder.RenameColumn(
                name: "tipo",
                table: "kumites",
                newName: "status");

            migrationBuilder.AddColumn<int>(
                name: "fase",
                table: "kumites",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "kohai1_fk",
                table: "kumites",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "kohai2_fk",
                table: "kumites",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "posicao",
                table: "kumites",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "vencedor_fk",
                table: "kumites",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_kumites_kohai1_fk",
                table: "kumites",
                column: "kohai1_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kumites_kohai2_fk",
                table: "kumites",
                column: "kohai2_fk");

            migrationBuilder.CreateIndex(
                name: "IX_kumites_vencedor_fk",
                table: "kumites",
                column: "vencedor_fk");

            migrationBuilder.AddForeignKey(
                name: "FK_kumites_kohais_kohai1_fk",
                table: "kumites",
                column: "kohai1_fk",
                principalTable: "kohais",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_kumites_kohais_kohai2_fk",
                table: "kumites",
                column: "kohai2_fk",
                principalTable: "kohais",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_kumites_kohais_vencedor_fk",
                table: "kumites",
                column: "vencedor_fk",
                principalTable: "kohais",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_kumites_kohais_kohai1_fk",
                table: "kumites");

            migrationBuilder.DropForeignKey(
                name: "FK_kumites_kohais_kohai2_fk",
                table: "kumites");

            migrationBuilder.DropForeignKey(
                name: "FK_kumites_kohais_vencedor_fk",
                table: "kumites");

            migrationBuilder.DropIndex(
                name: "IX_kumites_kohai1_fk",
                table: "kumites");

            migrationBuilder.DropIndex(
                name: "IX_kumites_kohai2_fk",
                table: "kumites");

            migrationBuilder.DropIndex(
                name: "IX_kumites_vencedor_fk",
                table: "kumites");

            migrationBuilder.DropColumn(
                name: "fase",
                table: "kumites");

            migrationBuilder.DropColumn(
                name: "kohai1_fk",
                table: "kumites");

            migrationBuilder.DropColumn(
                name: "kohai2_fk",
                table: "kumites");

            migrationBuilder.DropColumn(
                name: "posicao",
                table: "kumites");

            migrationBuilder.DropColumn(
                name: "vencedor_fk",
                table: "kumites");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "kumites",
                newName: "tipo");

            migrationBuilder.AddColumn<string>(
                name: "chave",
                table: "kumites",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
