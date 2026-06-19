using System.Text.Json;
using Practica8.Models;

namespace Practica8.Services
{
    public class LogService
    {
        private readonly string rutaArchivo =
            Path.Combine("Logs", "usuarios.json");


        public LogService()
        {
            CrearArchivoSiNoExiste();
        }


        private void CrearArchivoSiNoExiste()
        {
            try
            {
                string carpeta =
                    Path.GetDirectoryName(rutaArchivo)!;


                if (!Directory.Exists(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }


                if (!File.Exists(rutaArchivo))
                {
                    File.WriteAllText(rutaArchivo, "[]");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al crear el archivo de logs: "
                    + ex.Message);
            }
        }


        public async Task GuardarLogUsuario(Usuario usuario)
        {
            try
            {
                List<object> logs = new();


                if (File.Exists(rutaArchivo))
                {
                    string contenido =
                        await File.ReadAllTextAsync(rutaArchivo);


                    if (!string.IsNullOrWhiteSpace(contenido))
                    {
                        logs =
                            JsonSerializer.Deserialize<List<object>>(contenido)
                            ?? new List<object>();
                    }
                }


                logs.Add(new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Correo,
                    usuario.Username,
                    FechaRegistro = DateTime.Now
                });


                string nuevoJson =
                    JsonSerializer.Serialize(
                        logs,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });


                await File.WriteAllTextAsync(
                    rutaArchivo,
                    nuevoJson);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al guardar el log del usuario: "
                    + ex.Message);
            }
        }


        public async Task<string> LeerLogs()
        {
            try
            {
                if (!File.Exists(rutaArchivo))
                {
                    return "[]";
                }


                string contenido =
                    await File.ReadAllTextAsync(rutaArchivo);


                if (string.IsNullOrWhiteSpace(contenido))
                {
                    return "[]";
                }


                return contenido;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al leer el archivo de logs: "
                    + ex.Message);
            }
        }
    }
}
