using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Recetas.Application;
using Recetas.Application.DTOs;
using Recetas.Domain;
using Recetas.Infrastructure.Almacenamiento;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Recetas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecetasController : ControllerBase
    {
        private readonly RecetaService _recetaService;
        private readonly ArchivoService _archivoService;

        public RecetasController(
            RecetaService recetaService,
            ArchivoService archivoService)
        {
            _recetaService = recetaService;
            _archivoService = archivoService;
        }

        // GET: api/recetas
        [HttpGet]
        public IActionResult ObtenerTodas(
            string? buscar,
            string? ingrediente,
            int pagina = 1,
            int tamanioPagina = 10)
        {
            var recetas = _recetaService.Buscar(
                buscar,
                ingrediente,
                pagina,
                tamanioPagina);

            return Ok(recetas);
        }

        // GET: api/recetas/1
        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            return Ok(receta);
        }


        // POST: api/recetas
        [HttpPost]
        public IActionResult Agregar([FromBody] CrearRecetaDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new
                {
                    mensaje = "Los datos de la receta son obligatorios."
                });
            }

            if (_recetaService.ExisteNombre(dto.Nombre))
            {
                return Conflict(new
                {
                    mensaje = "Ya existe una receta con ese nombre."
                });
            }

            RecetaRespuestaDto receta;

            try
            {
                receta = _recetaService.Agregar(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "No se pudo registrar la receta.",
                    detalle = ex.InnerException?.Message ?? ex.Message
                });
            }

            return Created(
                $"/api/Recetas/{receta.Id}",
                receta);
        }



        // PUT: api/recetas/30
        [HttpPut("{id}")]
        public IActionResult Actualizar(
            int id,
            [FromBody] ActualizarRecetaDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new
                {
                    mensaje = "Los datos de la receta son obligatorios."
                });
            }

            // Verificar que la receta exista
            var recetaExistente = _recetaService.ObtenerPorId(id);

            if (recetaExistente == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            // Verificar que no exista otra receta con el mismo nombre
            if (_recetaService.ExisteNombre(dto.Nombre, id))
            {
                return Conflict(new
                {
                    mensaje = "Ya existe otra receta con ese nombre."
                });
            }

            try
            {
                var recetaActualizada =
                    _recetaService.Actualizar(id, dto);

                if (recetaActualizada == null)
                {
                    return NotFound(new
                    {
                        mensaje = "No se pudo actualizar la receta."
                    });
                }

                return Ok(recetaActualizada);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al actualizar la receta.",
                    detalle = ex.InnerException?.Message ?? ex.Message
                });
            }
        }



        // DELETE: api/recetas/1
        // Elimina la receta, su imagen y su video
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            // Obtener las rutas antes de eliminar el registro
            string? rutaImagen =
                _recetaService.ObtenerImagenRuta(id);

            string? rutaVideo =
                _recetaService.ObtenerVideoRuta(id);

            // Eliminar la receta de SQL Server
            bool eliminada = _recetaService.Eliminar(id);

            if (!eliminada)
            {
                return NotFound(new
                {
                    mensaje = "No se pudo eliminar la receta."
                });
            }

            // Eliminar los archivos físicos
            _archivoService.EliminarArchivo(rutaImagen);
            _archivoService.EliminarArchivo(rutaVideo);

            return NoContent();
        }




        // PUT: api/recetas/1/imagen-base64
        [HttpPut("{id}/imagen-base64")]
        public async Task<IActionResult> SubirImagenBase64(
            int id,
            [FromBody] ImagenBase64Dto dto)
        {
            if (dto == null)
            {
                return BadRequest(new
                {
                    mensaje = "Debe proporcionar los datos de la imagen."
                });
            }

            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            if (string.IsNullOrWhiteSpace(dto.ImagenBase64))
            {
                return BadRequest(new
                {
                    mensaje = "Debe proporcionar una imagen en Base64."
                });
            }

            string base64 = dto.ImagenBase64.Trim();

            // Permitir Base64 puro o URI de datos
            if (base64.StartsWith(
                "data:",
                StringComparison.OrdinalIgnoreCase))
            {
                int separador = base64.IndexOf(',');

                if (separador < 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "El formato Base64 no es válido."
                    });
                }

                base64 = base64[(separador + 1)..];
            }

            // Validar tamaño máximo de 5 MB
            long tamanoMaximo = 5 * 1024 * 1024;
            long tamanoEstimado = (long)base64.Length * 3 / 4;

            if (tamanoEstimado > tamanoMaximo + 2)
            {
                return StatusCode(413, new
                {
                    mensaje = "La imagen supera el tamaño máximo de 5 MB."
                });
            }

            byte[] contenido;

            try
            {
                contenido = Convert.FromBase64String(base64);
            }
            catch (FormatException)
            {
                return BadRequest(new
                {
                    mensaje = "El contenido Base64 no es válido."
                });
            }

            if (contenido.Length == 0)
            {
                return BadRequest(new
                {
                    mensaje = "La imagen está vacía."
                });
            }

            if (contenido.Length > tamanoMaximo)
            {
                return StatusCode(413, new
                {
                    mensaje = "La imagen supera el tamaño máximo de 5 MB."
                });
            }

            // Identificar el formato real de la imagen
            string extension;

            if (contenido.Length >= 3 &&
                contenido[0] == 0xFF &&
                contenido[1] == 0xD8 &&
                contenido[2] == 0xFF)
            {
                extension = ".jpg";
            }
            else if (contenido.Length >= 8 &&
                contenido[0] == 0x89 &&
                contenido[1] == 0x50 &&
                contenido[2] == 0x4E &&
                contenido[3] == 0x47 &&
                contenido[4] == 0x0D &&
                contenido[5] == 0x0A &&
                contenido[6] == 0x1A &&
                contenido[7] == 0x0A)
            {
                extension = ".png";
            }
            else if (contenido.Length >= 12 &&
                contenido[0] == 0x52 &&
                contenido[1] == 0x49 &&
                contenido[2] == 0x46 &&
                contenido[3] == 0x46 &&
                contenido[8] == 0x57 &&
                contenido[9] == 0x45 &&
                contenido[10] == 0x42 &&
                contenido[11] == 0x50)
            {
                extension = ".webp";
            }
            else
            {
                return StatusCode(415, new
                {
                    mensaje = "Formato no permitido. Utilice JPG, PNG o WebP."
                });
            }

            string rutaAnterior =
                _recetaService.ObtenerImagenRuta(id) ?? string.Empty;

            string nuevaRuta = string.Empty;

            try
            {
                // Guardar la nueva imagen en el servidor
                nuevaRuta = await _archivoService.GuardarArchivoAsync(
                    contenido,
                    "imagenes",
                    extension);

                bool actualizado =
                    _recetaService.ActualizarImagenRuta(id, nuevaRuta);

                if (!actualizado)
                {
                    _archivoService.EliminarArchivo(nuevaRuta);

                    return NotFound(new
                    {
                        mensaje = "No se pudo actualizar la ruta de la imagen."
                    });
                }
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(nuevaRuta))
                {
                    _archivoService.EliminarArchivo(nuevaRuta);
                }

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al guardar la imagen.",
                    detalle = ex.InnerException?.Message ?? ex.Message
                });
            }

            // Eliminar la imagen anterior después de actualizar la receta
            if (!string.IsNullOrWhiteSpace(rutaAnterior) &&
                rutaAnterior != nuevaRuta)
            {
                _archivoService.EliminarArchivo(rutaAnterior);
            }

            return Ok(new
            {
                mensaje = "Imagen guardada correctamente.",
                imagen = nuevaRuta
            });
        }




        // PUT: api/recetas/1/imagen
        // Carga de imagen mediante multipart/form-data
        [HttpPut("{id}/imagen")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> SubirImagen(
            int id,
            IFormFile archivo)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            if (archivo == null || archivo.Length == 0)
            {
                return BadRequest(new
                {
                    mensaje = "Debe seleccionar una imagen."
                });
            }

            const long tamanoMaximo = 5 * 1024 * 1024;

            if (archivo.Length > tamanoMaximo)
            {
                return StatusCode(413, new
                {
                    mensaje = "La imagen supera el tamaño máximo de 5 MB."
                });
            }

            string extensionOriginal =
                Path.GetExtension(archivo.FileName).ToLowerInvariant();

            string tipoContenido =
                archivo.ContentType?.ToLowerInvariant() ?? string.Empty;

            byte[] contenido;

            using (var memoria = new MemoryStream())
            {
                await archivo.CopyToAsync(memoria);
                contenido = memoria.ToArray();
            }

            string extensionDetectada;

            // Validar la firma real del archivo
            if (contenido.Length >= 3 &&
                contenido[0] == 0xFF &&
                contenido[1] == 0xD8 &&
                contenido[2] == 0xFF)
            {
                extensionDetectada = ".jpg";
            }
            else if (contenido.Length >= 8 &&
                contenido[0] == 0x89 &&
                contenido[1] == 0x50 &&
                contenido[2] == 0x4E &&
                contenido[3] == 0x47 &&
                contenido[4] == 0x0D &&
                contenido[5] == 0x0A &&
                contenido[6] == 0x1A &&
                contenido[7] == 0x0A)
            {
                extensionDetectada = ".png";
            }
            else if (contenido.Length >= 12 &&
                contenido[0] == 0x52 &&
                contenido[1] == 0x49 &&
                contenido[2] == 0x46 &&
                contenido[3] == 0x46 &&
                contenido[8] == 0x57 &&
                contenido[9] == 0x45 &&
                contenido[10] == 0x42 &&
                contenido[11] == 0x50)
            {
                extensionDetectada = ".webp";
            }
            else
            {
                return StatusCode(415, new
                {
                    mensaje = "Formato no permitido. Utilice JPG, PNG o WebP."
                });
            }

            bool formatoCorrecto =
                (extensionDetectada == ".jpg" &&
                 (extensionOriginal == ".jpg" || extensionOriginal == ".jpeg") &&
                 tipoContenido == "image/jpeg")
                ||
                (extensionDetectada == ".png" &&
                 extensionOriginal == ".png" &&
                 tipoContenido == "image/png")
                ||
                (extensionDetectada == ".webp" &&
                 extensionOriginal == ".webp" &&
                 tipoContenido == "image/webp");

            if (!formatoCorrecto)
            {
                return StatusCode(415, new
                {
                    mensaje = "La extensión, el MIME y el contenido de la imagen no coinciden."
                });
            }

            string? rutaAnterior =
                _recetaService.ObtenerImagenRuta(id);

            string nuevaRuta = string.Empty;

            try
            {
                nuevaRuta = await _archivoService.GuardarArchivoAsync(
                    contenido,
                    "imagenes",
                    extensionDetectada);

                bool actualizado =
                    _recetaService.ActualizarImagenRuta(id, nuevaRuta);

                if (!actualizado)
                {
                    _archivoService.EliminarArchivo(nuevaRuta);

                    return NotFound(new
                    {
                        mensaje = "No se pudo actualizar la ruta de la imagen."
                    });
                }
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(nuevaRuta))
                {
                    _archivoService.EliminarArchivo(nuevaRuta);
                }

                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al guardar la imagen.",
                    detalle = ex.InnerException?.Message ?? ex.Message
                });
            }

            // Eliminar la imagen anterior después de guardar la nueva
            if (!string.IsNullOrWhiteSpace(rutaAnterior) &&
                rutaAnterior != nuevaRuta)
            {
                _archivoService.EliminarArchivo(rutaAnterior);
            }

            return Ok(new
            {
                mensaje = "Imagen guardada correctamente.",
                imagen = nuevaRuta
            });
        }


        // GET: api/recetas/1/imagen
        [HttpGet("{id}/imagen")]
        public IActionResult ObtenerImagen(int id)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            string? rutaImagen =
                _recetaService.ObtenerImagenRuta(id);

            if (string.IsNullOrWhiteSpace(rutaImagen))
            {
                return NotFound(new
                {
                    mensaje = "Esta receta no tiene una imagen."
                });
            }

            string rutaCompleta =
                _archivoService.ObtenerRutaCompleta(rutaImagen);

            if (!System.IO.File.Exists(rutaCompleta))
            {
                return NotFound(new
                {
                    mensaje = "El archivo de imagen no existe."
                });
            }

            string extension =
                Path.GetExtension(rutaCompleta).ToLowerInvariant();

            string tipoContenido = extension switch
            {
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            return PhysicalFile(rutaCompleta, tipoContenido);
        }

        // DELETE: api/recetas/1/imagen
        [HttpDelete("{id}/imagen")]
        public IActionResult EliminarImagen(int id)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            string? rutaImagen =
                _recetaService.ObtenerImagenRuta(id);

            if (string.IsNullOrWhiteSpace(rutaImagen))
            {
                return NotFound(new
                {
                    mensaje = "La receta no tiene una imagen."
                });
            }

            // Eliminar la ruta de SQL Server
            bool actualizado =
                _recetaService.ActualizarImagenRuta(id, null);

            if (!actualizado)
            {
                return NotFound(new
                {
                    mensaje = "No se pudo eliminar la imagen."
                });
            }

            // Eliminar el archivo físico
            _archivoService.EliminarArchivo(rutaImagen);

            return NoContent();
        }

        // PUT: api/recetas/1/video
        [HttpPut("{id}/video")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(31 * 1024 * 1024)]

        public async Task<IActionResult> SubirVideo(
            int id,
            IFormFile archivo)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            if (archivo == null || archivo.Length == 0)
            {
                return BadRequest(new
                {
                    mensaje = "Debe seleccionar un video."
                });
            }

            // Validar tamaño máximo de 30 MB
            long tamanoMaximo = 30 * 1024 * 1024;

            if (archivo.Length > tamanoMaximo)
            {
                return StatusCode(413, new
                {
                    mensaje = "El video supera el tamaño máximo de 30 MB."
                });
            }

            // Validar extensión MP4
            if (!Path.GetExtension(archivo.FileName)
                .Equals(".mp4", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(415, new
                {
                    mensaje = "Solamente se permiten videos MP4."
                });
            }

            // Leer el contenido
            byte[] contenido;

            using (var memoria = new MemoryStream())
            {
                await archivo.CopyToAsync(memoria);
                contenido = memoria.ToArray();
            }

            // Validar firma MP4
            if (contenido.Length < 12 ||
                contenido[4] != 0x66 ||
                contenido[5] != 0x74 ||
                contenido[6] != 0x79 ||
                contenido[7] != 0x70)
            {
                return StatusCode(415, new
                {
                    mensaje = "El contenido del archivo no es un MP4 válido."
                });
            }

            string nuevaRuta =
                await _archivoService.GuardarArchivoAsync(
                    contenido,
                    "videos",
                    ".mp4");

            string? rutaAnterior =
                _recetaService.ObtenerVideoRuta(id);

            bool actualizado =
                _recetaService.ActualizarVideoRuta(id, nuevaRuta);

            if (!actualizado)
            {
                _archivoService.EliminarArchivo(nuevaRuta);

                return NotFound(new
                {
                    mensaje = "No se pudo actualizar la receta."
                });
            }

            // Eliminar el video anterior
            if (!string.IsNullOrWhiteSpace(rutaAnterior))
            {
                _archivoService.EliminarArchivo(rutaAnterior);
            }

            return Ok(new
            {
                mensaje = "Video guardado correctamente.",
                video = nuevaRuta
            });
        }

        // GET: api/recetas/1/video
        [HttpGet("{id}/video")]
        public IActionResult ObtenerVideo(int id)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            string? rutaVideo =
                _recetaService.ObtenerVideoRuta(id);

            if (string.IsNullOrWhiteSpace(rutaVideo))
            {
                return NotFound(new
                {
                    mensaje = "Esta receta no tiene un video."
                });
            }

            string rutaCompleta =
                _archivoService.ObtenerRutaCompleta(rutaVideo);

            if (!System.IO.File.Exists(rutaCompleta))
            {
                return NotFound(new
                {
                    mensaje = "El archivo de video no existe."
                });
            }

            // Habilitar reproducción mediante rangos HTTP
            return PhysicalFile(
                rutaCompleta,
                "video/mp4",
                enableRangeProcessing: true);
        }

        // DELETE: api/recetas/1/video
        [HttpDelete("{id}/video")]
        public IActionResult EliminarVideo(int id)
        {
            var receta = _recetaService.ObtenerPorId(id);

            if (receta == null)
            {
                return NotFound(new
                {
                    mensaje = "Receta no encontrada."
                });
            }

            string? rutaVideo =
                _recetaService.ObtenerVideoRuta(id);

            if (string.IsNullOrWhiteSpace(rutaVideo))
            {
                return NotFound(new
                {
                    mensaje = "La receta no tiene un video."
                });
            }

            // Quitar primero la ruta de la base de datos
            bool actualizado =
                _recetaService.ActualizarVideoRuta(id, null);

            if (!actualizado)
            {
                return StatusCode(500, new
                {
                    mensaje = "No se pudo eliminar la ruta del video."
                });
            }

            // Eliminar el archivo físico
            try
            {
                _archivoService.EliminarArchivo(rutaVideo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "El video se desvinculó de la receta, pero no se pudo eliminar el archivo físico.",
                    detalle = ex.Message
                });
            }

            return NoContent();
        }
    }
}