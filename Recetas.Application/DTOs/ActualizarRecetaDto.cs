
namespace Recetas.Application.DTOs
{
    public class ActualizarRecetaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Ingredientes { get; set; } = string.Empty;
        public string Instrucciones { get; set; } = string.Empty;

        public int CategoriaId { get; set; }

        public string Dificultad { get; set; } = "Media";

        public int TiempoPreparacionMin { get; set; }

        public int Porciones { get; set; }
    }
}
