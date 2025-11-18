using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdontoAnamnese_API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Anamneses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    NomeCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Genero = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContatoEmergencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DoencasCronicas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alergias = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Medicamentos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CirugiasAnteriores = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fumante = table.Column<bool>(type: "bit", nullable: false),
                    ConsomeAlcool = table.Column<bool>(type: "bit", nullable: false),
                    NivelAtividadeFisica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HistoricoOdontologico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemMedoOdontologico = table.Column<bool>(type: "bit", nullable: false),
                    DescricaoMedoOdontologico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataPreenchimento = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    DataAprovacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DentistaAprovadorId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pendente"),
                    Observacoes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlunoResponsavelId = table.Column<int>(type: "int", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    DataUltimaAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anamneses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Anamneses_DataPreenchimento",
                table: "Anamneses",
                column: "DataPreenchimento");

            migrationBuilder.CreateIndex(
                name: "IX_Anamneses_PacienteId",
                table: "Anamneses",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Anamneses_Status",
                table: "Anamneses",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Anamneses");
        }
    }
}
