using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bushido_api.Migrations
{
    /// <inheritdoc />
    public partial class AjusteKumitef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tipo",
                table: "kumites",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tipo",
                table: "kumites");
        }
    }
}
