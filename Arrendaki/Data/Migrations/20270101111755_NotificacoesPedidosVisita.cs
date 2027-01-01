using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrendaki.Data.Migrations
{
    /// <inheritdoc />
    public partial class NotificacoesPedidosVisita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RespostaVisualizada",
                table: "PedidosVisita",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RespostaVisualizada",
                table: "PedidosVisita");
        }
    }
}
