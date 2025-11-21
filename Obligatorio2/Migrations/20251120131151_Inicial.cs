using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Obligatorio2.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Preguntas",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Numeros = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Secuencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreguntaTexto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodigoPregunta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Proposicion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodigoProposicion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RespuestaCorrecta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Preguntas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Preguntas");
        }
    }
}
