using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojaCarroAPI.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarBanco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_carro_cliente_ClienteId",
                table: "carro");

            migrationBuilder.DropIndex(
                name: "IX_carro_ClienteId",
                table: "carro");

            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "carro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ClienteId",
                table: "carro",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_carro_ClienteId",
                table: "carro",
                column: "ClienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_carro_cliente_ClienteId",
                table: "carro",
                column: "ClienteId",
                principalTable: "cliente",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
