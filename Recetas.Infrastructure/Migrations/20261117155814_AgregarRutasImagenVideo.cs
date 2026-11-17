using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recetas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarRutasImagenVideo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenRuta",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoRuta",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImagenRuta", "VideoRuta" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImagenRuta", "VideoRuta" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenRuta",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "VideoRuta",
                table: "Recetas");
        }
    }
}
