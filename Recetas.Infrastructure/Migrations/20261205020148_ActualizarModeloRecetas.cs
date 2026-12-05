
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recetas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarModeloRecetas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Eliminar la columna anterior
            migrationBuilder.DropColumn(
                name: "Instrucciones",
                table: "Recetas");

            // Modificar Nombre
            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Recetas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // Modificar Ingredientes
            migrationBuilder.AlterColumn<string>(
                name: "Ingredientes",
                table: "Recetas",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // Modificar Descripcion
            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // Agregar CategoriaId
            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "Recetas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Agregar Dificultad
            migrationBuilder.AddColumn<int>(
                name: "Dificultad",
                table: "Recetas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Agregar FechaCreacion
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Recetas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(
                    1, 1, 1, 0, 0, 0, 0,
                    DateTimeKind.Unspecified));

            // Agregar Pasos
            migrationBuilder.AddColumn<string>(
                name: "Pasos",
                table: "Recetas",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: false,
                defaultValue: "");

            // Agregar Porciones
            migrationBuilder.AddColumn<int>(
                name: "Porciones",
                table: "Recetas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Agregar TiempoPreparacionMin
            migrationBuilder.AddColumn<int>(
                name: "TiempoPreparacionMin",
                table: "Recetas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Crear tabla Categorias
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation(
                            "SqlServer:Identity",
                            "1, 1"),

                    Nombre = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    Descripcion = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_Categorias",
                        x => x.Id);
                });

            // Insertar categoría General
            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[]
                {
                    "Id",
                    "Descripcion",
                    "Nombre"
                },
                values: new object[]
                {
                    1,
                    "Categoría general de recetas",
                    "General"
                });

            // Actualizar datos de Baleadas
            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[]
                {
                    "CategoriaId",
                    "Dificultad",
                    "FechaCreacion",
                    "Pasos",
                    "Porciones",
                    "TiempoPreparacionMin"
                },
                values: new object[]
                {
                    1,
                    1,
                    new DateTime(
                        2025, 1, 1, 0, 0, 0, 0,
                        DateTimeKind.Utc),
                    "Preparar la tortilla y agregar los ingredientes.",
                    4,
                    15
                });

            // Actualizar datos de Pollo con tajadas
            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[]
                {
                    "CategoriaId",
                    "Dificultad",
                    "FechaCreacion",
                    "Pasos",
                    "Porciones",
                    "TiempoPreparacionMin"
                },
                values: new object[]
                {
                    1,
                    2,
                    new DateTime(
                        2025, 1, 1, 0, 0, 0, 0,
                        DateTimeKind.Utc),
                    "Cocinar el pollo y servir con tajadas.",
                    4,
                    45
                });

            // Crear índice de CategoriaId
            migrationBuilder.CreateIndex(
                name: "IX_Recetas_CategoriaId",
                table: "Recetas",
                column: "CategoriaId");

            // Asegurar que exista la categoría General
            migrationBuilder.Sql(@"
                IF NOT EXISTS (
                    SELECT 1
                    FROM Categorias
                    WHERE Id = 1
                )
                BEGIN
                    SET IDENTITY_INSERT Categorias ON;

                    INSERT INTO Categorias
                        (Id, Nombre, Descripcion)
                    VALUES
                        (1, 'General',
                         'Categoría general de recetas');

                    SET IDENTITY_INSERT Categorias OFF;
                END
            ");

            // Corregir recetas con categoría inexistente
            migrationBuilder.Sql(@"
                UPDATE Recetas
                SET CategoriaId = 1
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Categorias
                    WHERE Categorias.Id = Recetas.CategoriaId
                )
            ");

            // Crear llave foránea
            migrationBuilder.AddForeignKey(
                name: "FK_Recetas_Categorias_CategoriaId",
                table: "Recetas",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recetas_Categorias_CategoriaId",
                table: "Recetas");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_Recetas_CategoriaId",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "Dificultad",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "Pasos",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "Porciones",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "TiempoPreparacionMin",
                table: "Recetas");

            migrationBuilder.AlterColumn<string>(
                name: "Nombre",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Ingredientes",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Instrucciones",
                table: "Recetas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Instrucciones",
                value: "Preparar la tortilla y agregar los ingredientes.");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Instrucciones",
                value: "Cocinar el pollo y servir con tajadas.");
        }
    }
}
