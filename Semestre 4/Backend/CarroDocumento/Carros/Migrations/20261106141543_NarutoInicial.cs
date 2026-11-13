using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Veiculos.Migrations
{
    /// <inheritdoc />
    public partial class NarutoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Naruto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomePersonagem = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Cla = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MelhorJutsu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Vila = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ChakraNature = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Sensei = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Idade = table.Column<int>(type: "int", nullable: false),
                    Vivo = table.Column<bool>(type: "bit", nullable: false),
                    JutsuSecundario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Frase = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Naruto", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Naruto");
        }
    }
}
