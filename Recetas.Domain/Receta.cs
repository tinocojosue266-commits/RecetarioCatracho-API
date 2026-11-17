
namespace Recetas.Domain
{
    public class Receta
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Ingredientes { get; set; } = string.Empty;

        public string Instrucciones { get; set; } = string.Empty;

        // Ruta donde se almacena la imagen
        public string? ImagenRuta { get; set; }

        // Ruta donde se almacena el video
        public string? VideoRuta { get; set; }
    }
}

