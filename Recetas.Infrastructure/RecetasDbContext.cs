using Microsoft.EntityFrameworkCore;
using Recetas.Domain;

namespace Recetas.Infrastructure
{
    public class RecetasDbContext : DbContext
    {
        public RecetasDbContext(
            DbContextOptions<RecetasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Receta> Recetas { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Categorías iniciales. Se conserva General con Id = 1
            // para no modificar las recetas que ya la utilizan.
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria
                {
                    Id = 1,
                    Nombre = "General",
                    Descripcion = "Categoría general de recetas"
                },
                new Categoria
                {
                    Id = 2,
                    Nombre = "Desayuno",
                    Descripcion = "Recetas para el desayuno"
                },
                new Categoria
                {
                    Id = 3,
                    Nombre = "Almuerzo",
                    Descripcion = "Recetas para el almuerzo"
                },
                new Categoria
                {
                    Id = 4,
                    Nombre = "Cena",
                    Descripcion = "Recetas para la cena"
                },
                new Categoria
                {
                    Id = 5,
                    Nombre = "Postre",
                    Descripcion = "Recetas de postres y dulces"
                },
                new Categoria
                {
                    Id = 6,
                    Nombre = "Bebida",
                    Descripcion = "Recetas de bebidas"
                },
                new Categoria
                {
                    Id = 7,
                    Nombre = "Antojito",
                    Descripcion = "Recetas de antojitos hondureños"
                }
            );

            // Se conservan las recetas iniciales existentes.
            modelBuilder.Entity<Receta>().HasData(
                new Receta
                {
                    Id = 1,
                    Nombre = "Baleadas",
                    CategoriaId = 1,
                    Dificultad = Dificultad.Facil,
                    TiempoPreparacionMin = 15,
                    Porciones = 4,
                    Descripcion = "Comida tradicional hondureña",
                    Ingredientes = "Tortilla, frijoles, queso y mantequilla",
                    Pasos = "Preparar la tortilla y agregar los ingredientes.",
                    FechaCreacion = new DateTime(
                        2025, 1, 1, 0, 0, 0,
                        DateTimeKind.Utc)
                },
                new Receta
                {
                    Id = 2,
                    Nombre = "Pollo con tajadas",
                    CategoriaId = 1,
                    Dificultad = Dificultad.Media,
                    TiempoPreparacionMin = 45,
                    Porciones = 4,
                    Descripcion = "Plato típico hondureño",
                    Ingredientes = "Pollo, plátano, repollo y salsa",
                    Pasos = "Cocinar el pollo y servir con tajadas.",
                    FechaCreacion = new DateTime(
                        2025, 1, 1, 0, 0, 0,
                        DateTimeKind.Utc)
                }
            );
        }
    }
}