using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arrendaki.Data.Migrations
{
    /// <inheritdoc />
    public partial class DadosImovel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Imoveis",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "Imoveis",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Municipio",
                table: "Imoveis",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PrecoMensal",
                table: "Imoveis",
                type: "decimal(14,2)",
                precision: 14,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Imoveis",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tipologia",
                table: "Imoveis",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "Municipio",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "PrecoMensal",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Imoveis");

            migrationBuilder.DropColumn(
                name: "Tipologia",
                table: "Imoveis");
        }
    }
}
