using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace App.Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Nobels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Categoria = table.Column<string>(type: "longtext", nullable: false),
                    Premio = table.Column<string>(type: "longtext", nullable: false),
                    Motivacion = table.Column<string>(type: "longtext", nullable: true),
                    PorcentajePremio = table.Column<string>(type: "longtext", nullable: false),
                    IdGalardonado = table.Column<int>(type: "int", nullable: false),
                    TypeGalardonado = table.Column<string>(type: "longtext", nullable: false),
                    NombreCompleto = table.Column<string>(type: "longtext", nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CiudadNacimiento = table.Column<string>(type: "longtext", nullable: true),
                    PaisNacimiento = table.Column<string>(type: "longtext", nullable: true),
                    Sexo = table.Column<string>(type: "longtext", nullable: true),
                    NombreOrganizacion = table.Column<string>(type: "longtext", nullable: true),
                    CiudadOrganizacion = table.Column<string>(type: "longtext", nullable: true),
                    PaisOrganizacion = table.Column<string>(type: "longtext", nullable: true),
                    FechaMuerte = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CiudadMuerte = table.Column<string>(type: "longtext", nullable: true),
                    PaisMuerte = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nobels", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Nobels");
        }
    }
}
