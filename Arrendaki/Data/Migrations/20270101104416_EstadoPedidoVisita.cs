using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Arrendaki.Data.Migrations
{
    /// <inheritdoc />
    public partial class EstadoPedidoVisita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "PedidosVisita",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Pendente");

            migrationBuilder.AddColumn<string>(
                name: "UtilizadorId",
                table: "PedidosVisita",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DestaqueAte",
                table: "Imoveis",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Estado",
                table: "Imoveis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublicadoAte",
                table: "Imoveis",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Pagamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ImovelId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Comprovativo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AprovadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    MotivoRejeicao = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagamentos_Imoveis_ImovelId",
                        column: x => x.ImovelId,
                        principalTable: "Imoveis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosVisita_UtilizadorId",
                table: "PedidosVisita",
                column: "UtilizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_ImovelId",
                table: "Pagamentos",
                column: "ImovelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_PedidosVisita_UtilizadorId",
                table: "PedidosVisita");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "PedidosVisita");

            migrationBuilder.DropColumn(
                name: "UtilizadorId",
                table: "PedidosVisita");

            migrationBuilder.DropColumn(
                name: "DestaqueAte",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "PublicadoAte",
                table: "Imoveis");
        }
    }
}
