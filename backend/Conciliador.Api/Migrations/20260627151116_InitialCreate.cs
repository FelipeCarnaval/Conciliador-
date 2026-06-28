using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Conciliador.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conciliacoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NomeArquivoA = table.Column<string>(type: "text", nullable: false),
                    NomeArquivoB = table.Column<string>(type: "text", nullable: false),
                    TotalLinhasA = table.Column<int>(type: "integer", nullable: false),
                    TotalLinhasB = table.Column<int>(type: "integer", nullable: false),
                    QtdConciliados = table.Column<int>(type: "integer", nullable: false),
                    QtdDivergencias = table.Column<int>(type: "integer", nullable: false),
                    QtdProvaveis = table.Column<int>(type: "integer", nullable: false),
                    QtdSoEmA = table.Column<int>(type: "integer", nullable: false),
                    QtdSoEmB = table.Column<int>(type: "integer", nullable: false),
                    ValorConciliado = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    ToleranciaDias = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conciliacoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItensConciliacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConciliacaoId = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: true),
                    Descricao = table.Column<string>(type: "text", nullable: false),
                    Documento = table.Column<string>(type: "text", nullable: true),
                    ValorA = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    ValorB = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    Delta = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    Similaridade = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensConciliacao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItensConciliacao_Conciliacoes_ConciliacaoId",
                        column: x => x.ConciliacaoId,
                        principalTable: "Conciliacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conciliacoes_CriadoEm",
                table: "Conciliacoes",
                column: "CriadoEm");

            migrationBuilder.CreateIndex(
                name: "IX_ItensConciliacao_ConciliacaoId",
                table: "ItensConciliacao",
                column: "ConciliacaoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItensConciliacao");

            migrationBuilder.DropTable(
                name: "Conciliacoes");
        }
    }
}
