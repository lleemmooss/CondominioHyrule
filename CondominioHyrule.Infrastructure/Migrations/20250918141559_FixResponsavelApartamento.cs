using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondominioHyrule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixResponsavelApartamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ResponsavelId1",
                table: "apartamentos",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_apartamentos_CondominioId",
                table: "apartamentos",
                column: "CondominioId");

            migrationBuilder.CreateIndex(
                name: "IX_apartamentos_ResponsavelId1",
                table: "apartamentos",
                column: "ResponsavelId1");

            migrationBuilder.CreateIndex(
                name: "IX_apartamentos_TorreId",
                table: "apartamentos",
                column: "TorreId");

            migrationBuilder.AddForeignKey(
                name: "FK_apartamentos_condominios_CondominioId",
                table: "apartamentos",
                column: "CondominioId",
                principalTable: "condominios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_apartamentos_moradores_ResponsavelId1",
                table: "apartamentos",
                column: "ResponsavelId1",
                principalTable: "moradores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_apartamentos_torres_TorreId",
                table: "apartamentos",
                column: "TorreId",
                principalTable: "torres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_apartamentos_condominios_CondominioId",
                table: "apartamentos");

            migrationBuilder.DropForeignKey(
                name: "FK_apartamentos_moradores_ResponsavelId1",
                table: "apartamentos");

            migrationBuilder.DropForeignKey(
                name: "FK_apartamentos_torres_TorreId",
                table: "apartamentos");

            migrationBuilder.DropIndex(
                name: "IX_apartamentos_CondominioId",
                table: "apartamentos");

            migrationBuilder.DropIndex(
                name: "IX_apartamentos_ResponsavelId1",
                table: "apartamentos");

            migrationBuilder.DropIndex(
                name: "IX_apartamentos_TorreId",
                table: "apartamentos");

            migrationBuilder.DropColumn(
                name: "ResponsavelId1",
                table: "apartamentos");
        }
    }
}
