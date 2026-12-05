
using Recetas.Application.DTOs;
using Recetas.Domain;

namespace Recetas.Application
{
    public class RecetaService
    {
        private readonly IRecetaRepository _recetaRepository;

        public RecetaService(IRecetaRepository recetaRepository)
        {
            _recetaRepository = recetaRepository;
        }

        private static Dificultad ConvertirDificultad(string? dificultad)
        {
            if (Enum.TryParse<Dificultad>(
                dificultad,
                true,
                out var resultado) &&
                Enum.IsDefined(typeof(Dificultad), resultado))
            {
                return resultado;
            }

            return Dificultad.Media;
        }

        private static RecetaRespuestaDto ConvertirRespuesta(Receta r)
        {
            return new RecetaRespuestaDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion ?? string.Empty,
                Ingredientes = r.Ingredientes,
                Instrucciones = r.Instrucciones,
                CategoriaId = r.CategoriaId,
                Dificultad = r.Dificultad.ToString(),
                TiempoPreparacionMin = r.TiempoPreparacionMin,
                Porciones = r.Porciones,
                ImagenRuta = r.ImagenRuta,
                VideoRuta = r.VideoRuta
            };
        }

        public List<RecetaRespuestaDto> ObtenerTodas()
        {
            return _recetaRepository
                .ObtenerTodas()
                .Select(ConvertirRespuesta)
                .ToList();
        }

        public List<RecetaRespuestaDto> Buscar(
            string? buscar,
            string? ingrediente,
            int pagina = 1,
            int tamanioPagina = 10)
        {
            var recetas = _recetaRepository
                .ObtenerTodas()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                recetas = recetas.Where(r =>
                    r.Nombre.Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(ingrediente))
            {
                recetas = recetas.Where(r =>
                    r.Ingredientes.Contains(
                        ingrediente,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (pagina < 1)
                pagina = 1;

            if (tamanioPagina < 1)
                tamanioPagina = 10;

            recetas = recetas
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina);

            return recetas
                .Select(ConvertirRespuesta)
                .ToList();
        }

        public RecetaRespuestaDto? ObtenerPorId(int id)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            if (receta == null)
                return null;

            return ConvertirRespuesta(receta);
        }

        public bool ExisteNombre(
            string nombre,
            int? idExcluir = null)
        {
            var recetas = _recetaRepository.ObtenerTodas();

            return recetas.Any(r =>
                r.Nombre.Equals(
                    nombre,
                    StringComparison.OrdinalIgnoreCase) &&
                (!idExcluir.HasValue ||
                 r.Id != idExcluir.Value));
        }

        public RecetaRespuestaDto Agregar(CrearRecetaDto dto)
        {
            var receta = new Receta
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Ingredientes = dto.Ingredientes,
                Instrucciones = dto.Instrucciones,
                CategoriaId = dto.CategoriaId,
                Dificultad = ConvertirDificultad(dto.Dificultad),
                TiempoPreparacionMin = dto.TiempoPreparacionMin,
                Porciones = dto.Porciones
            };

            _recetaRepository.Agregar(receta);

            return ConvertirRespuesta(receta);
        }

        public RecetaRespuestaDto? Actualizar(
            int id,
            ActualizarRecetaDto dto)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            if (receta == null)
                return null;

            receta.Nombre = dto.Nombre;
            receta.Descripcion = dto.Descripcion;
            receta.Ingredientes = dto.Ingredientes;
            receta.Instrucciones = dto.Instrucciones;
            receta.CategoriaId = dto.CategoriaId;
            receta.Dificultad =
                ConvertirDificultad(dto.Dificultad);
            receta.TiempoPreparacionMin =
                dto.TiempoPreparacionMin;
            receta.Porciones = dto.Porciones;

            _recetaRepository.Actualizar(receta);

            return ConvertirRespuesta(receta);
        }

        public bool Eliminar(int id)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            if (receta == null)
                return false;

            _recetaRepository.Eliminar(id);

            return true;
        }

        public string? ObtenerImagenRuta(int id)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            return receta?.ImagenRuta;
        }

        public bool ActualizarImagenRuta(int id, string? ruta)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            if (receta == null)
                return false;

            receta.ImagenRuta = ruta;

            _recetaRepository.Actualizar(receta);

            return true;
        }

        public string? ObtenerVideoRuta(int id)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            return receta?.VideoRuta;
        }

        public bool ActualizarVideoRuta(int id, string? ruta)
        {
            var receta = _recetaRepository.ObtenerPorId(id);

            if (receta == null)
                return false;

            receta.VideoRuta = ruta;

            _recetaRepository.Actualizar(receta);

            return true;
        }
    }
}
