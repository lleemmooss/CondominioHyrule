using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondominioHyrule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveResponsavelApartamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_apartamentos_moradores_ResponsavelId1",
                table: "apartamentos");

            migrationBuilder.DropIndex(
                name: "IX_apartamentos_ResponsavelId1",
                table: "apartamentos");

            migrationBuilder.DropColumn(
                name: "ResponsavelId",
                table: "apartamentos");

            migrationBuilder.DropColumn(
                name: "ResponsavelId1",
                table: "apartamentos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ResponsavelId",
                table: "apartamentos",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ResponsavelId1",
                table: "apartamentos",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_apartamentos_ResponsavelId1",
                table: "apartamentos",
                column: "ResponsavelId1");

            migrationBuilder.AddForeignKey(
                name: "FK_apartamentos_moradores_ResponsavelId1",
                table: "apartamentos",
                column: "ResponsavelId1",
                principalTable: "moradores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
