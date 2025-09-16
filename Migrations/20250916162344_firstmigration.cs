using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReadXML.Migrations
{
    /// <inheritdoc />
    public partial class firstmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotaFiscais",
                columns: table => new
                {
                    NumeroNota = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CnpjPrestador = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CnpjTomador = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaFiscais", x => x.NumeroNota);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotaFiscais");
        }
    }
}
