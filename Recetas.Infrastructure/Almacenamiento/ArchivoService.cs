
using System;
using System.IO;
using System.Threading.Tasks;

namespace Recetas.Infrastructure.Almacenamiento
{
    public class ArchivoService
    {
        private readonly string _rutaBase;

        public ArchivoService(string rutaBase)
        {
            _rutaBase = rutaBase;
        }

        // Guardar imagen o video
        public async Task<string> GuardarArchivoAsync(
            byte[] contenido,
            string carpeta,
            string extension)
        {
            string nombreArchivo = $"{Guid.NewGuid()}{extension}";

            string directorio = Path.Combine(_rutaBase, carpeta);

            Directory.CreateDirectory(directorio);

            string rutaCompleta = Path.Combine(
                directorio,
                nombreArchivo);

            await File.WriteAllBytesAsync(
                rutaCompleta,
                contenido);

            return Path.Combine(carpeta, nombreArchivo)
                .Replace("\\", "/");
        }

        // Obtener ruta física del archivo
        public string ObtenerRutaCompleta(string rutaRelativa)
        {
            return Path.Combine(
                _rutaBase,
                rutaRelativa.Replace(
                    '/',
                    Path.DirectorySeparatorChar));
        }

        // Eliminar archivo físico
        public void EliminarArchivo(string? rutaRelativa)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
            {
                return;
            }

            string rutaCompleta = ObtenerRutaCompleta(rutaRelativa);

            if (File.Exists(rutaCompleta))
            {
                File.Delete(rutaCompleta);
            }
        }
    }
}
