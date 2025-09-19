using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondominioHyrule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixMedicao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_medicoes_apartamentos_HidrometroId",
                table: "medicoes");

            migrationBuilder.RenameColumn(
                name: "HidrometroId",
                table: "medicoes",
                newName: "GasometroId");

            migrationBuilder.RenameIndex(
                name: "IX_medicoes_HidrometroId",
                table: "medicoes",
                newName: "IX_medicoes_GasometroId");

            migrationBuilder.AddForeignKey(
                name: "FK_medicoes_gasometros_GasometroId",
                table: "medicoes",
                column: "GasometroId",
                principalTable: "gasometros",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_medicoes_gasometros_GasometroId",
                table: "medicoes");

            migrationBuilder.RenameColumn(
                name: "GasometroId",
                table: "medicoes",
                newName: "HidrometroId");

            migrationBuilder.RenameIndex(
                name: "IX_medicoes_GasometroId",
                table: "medicoes",
                newName: "IX_medicoes_HidrometroId");

            migrationBuilder.AddForeignKey(
                name: "FK_medicoes_apartamentos_HidrometroId",
                table: "medicoes",
                column: "HidrometroId",
                principalTable: "apartamentos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
