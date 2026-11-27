using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class usuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TypeGalardonado",
                table: "Nobels",
                newName: "TipoGalardonado");

            migrationBuilder.RenameColumn(
                name: "Anio",
                table: "Nobels",
                newName: "Anyo");

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Password = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.RenameColumn(
                name: "TipoGalardonado",
                table: "Nobels",
                newName: "TypeGalardonado");

            migrationBuilder.RenameColumn(
                name: "Anyo",
                table: "Nobels",
                newName: "Anio");
        }
    }
}
