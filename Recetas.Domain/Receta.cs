
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Recetas.Domain
{
    public class Receta
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        public Dificultad Dificultad { get; set; }
            = Dificultad.Media;

        [Range(1, 600)]
        public int TiempoPreparacionMin { get; set; }

        [Range(1, 50)]
        public int Porciones { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Ingredientes { get; set; } = string.Empty;

        [Required]
        [MaxLength(4000)]
        public string Pasos { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string? ImagenRuta { get; set; }

        public string? VideoRuta { get; set; }

        public DateTime FechaCreacion { get; set; }
            = DateTime.UtcNow;

        // Compatibilidad con el servicio anterior
        [NotMapped]
        public string Instrucciones
        {
            get => Pasos;
            set => Pasos = value;
        }
    }
}
