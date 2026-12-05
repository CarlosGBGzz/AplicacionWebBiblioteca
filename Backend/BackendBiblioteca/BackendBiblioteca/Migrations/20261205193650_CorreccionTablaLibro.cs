using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendBiblioteca.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionTablaLibro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "anio",
                table: "Libros",
                newName: "Anio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Anio",
                table: "Libros",
                newName: "anio");
        }
    }
}
