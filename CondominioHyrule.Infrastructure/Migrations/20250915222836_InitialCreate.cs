using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondominioHyrule.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "apartamentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CondominioId = table.Column<Guid>(type: "uuid", nullable: false),
                    TorreId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponsavelId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_apartamentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "condominios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Endereco = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Cep = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Bairro = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Cidade = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Uf = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_condominios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "funcionarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Password = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UserRole = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_funcionarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "gasometros",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Identificador = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ApartamentoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gasometros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_gasometros_apartamentos_ApartamentoId",
                        column: x => x.ApartamentoId,
                        principalTable: "apartamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "moradores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CPF = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    Endereco = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TipoMorador = table.Column<int>(type: "integer", nullable: false),
                    ApartamentoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Ativo = table.Column<bool>(type: "boolean", nullable: false),
                    DataEntrada = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DataSaida = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_moradores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_moradores_apartamentos_ApartamentoId",
                        column: x => x.ApartamentoId,
                        principalTable: "apartamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "torres",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Identificacao = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CondominioId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_torres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_torres_condominios_CondominioId",
                        column: x => x.CondominioId,
                        principalTable: "condominios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medicoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HidrometroId = table.Column<Guid>(type: "uuid", nullable: false),
                    FuncionarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataMedicao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ValorConsumo = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Periodicidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_medicoes_apartamentos_HidrometroId",
                        column: x => x.HidrometroId,
                        principalTable: "apartamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medicoes_funcionarios_FuncionarioId",
                        column: x => x.FuncionarioId,
                        principalTable: "funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "funcionarios",
                columns: new[] { "Id", "Nome", "Password", "UserRole", "Username" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "Administrador do Sistema", "$2b$10$hP38z30RjHUZGzP6D8/Msu/lPP5Bk6M7WaXpF44RQW72hgMiG6ET2", 1, "administrador" });

            migrationBuilder.CreateIndex(
                name: "IX_gasometros_ApartamentoId",
                table: "gasometros",
                column: "ApartamentoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_medicoes_FuncionarioId",
                table: "medicoes",
                column: "FuncionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_medicoes_HidrometroId",
                table: "medicoes",
                column: "HidrometroId");

            migrationBuilder.CreateIndex(
                name: "IX_moradores_ApartamentoId",
                table: "moradores",
                column: "ApartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_torres_CondominioId",
                table: "torres",
                column: "CondominioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "gasometros");

            migrationBuilder.DropTable(
                name: "medicoes");

            migrationBuilder.DropTable(
                name: "moradores");

            migrationBuilder.DropTable(
                name: "torres");

            migrationBuilder.DropTable(
                name: "funcionarios");

            migrationBuilder.DropTable(
                name: "apartamentos");

            migrationBuilder.DropTable(
                name: "condominios");
        }
    }
}
