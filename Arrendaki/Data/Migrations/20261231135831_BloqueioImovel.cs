using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrendaki.Data.Migrations
{
    /// <inheritdoc />
    public partial class BloqueioImovel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Bloqueado",
                table: "Imoveis",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bloqueado",
                table: "Imoveis");
        }
    }
}
