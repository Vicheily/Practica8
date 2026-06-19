using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Practica8.Data;
using Practica8.Models;
using Practica8.Services;

namespace Practica8.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly LogService _logService;


        public UsuariosController(
            AppDbContext context,
            LogService logService)
        {
            _context = context;
            _logService = logService;
        }


        // GET /api/usuarios
        // Obtener todos los usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios.ToListAsync();

            return Ok(usuarios);
        }


        // GET /api/usuarios/logs
        // Obtener historial de registros desde archivo JSON
        [HttpGet("logs")]
        public async Task<IActionResult> ObtenerLogs()
        {
            try
            {
                string logs = await _logService.LeerLogs();


                if (string.IsNullOrWhiteSpace(logs) || logs == "[]")
                {
                    return Ok(new
                    {
                        mensaje = "No existen registros en el historial."
                    });
                }


                return Content(
                    logs,
                    "application/json");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al leer el archivo de logs.",
                    detalle = ex.Message
                });
            }
        }


        // GET /api/usuarios/{id}
        // Obtener un usuario por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);


            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = $"Usuario con ID {id} no encontrado."
                });
            }


            return Ok(usuario);
        }


        // POST /api/usuarios
        // Crear nuevo usuario y generar log
        [HttpPost]
        public async Task<ActionResult<Usuario>> CrearUsuario(Usuario usuario)
        {
            bool correoExiste = await _context.Usuarios
                .AnyAsync(u =>
                    u.Correo.ToLower() == usuario.Correo.ToLower());


            if (correoExiste)
            {
                return BadRequest(new
                {
                    mensaje = "El correo electrónico ya está en uso."
                });
            }


            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();


            // Guardar registro en archivo JSON
            await _logService.GuardarLogUsuario(usuario);


            return CreatedAtAction(
                nameof(GetUsuario),
                new
                {
                    id = usuario.Id
                },
                usuario);
        }


        // PUT /api/usuarios/{id}
        // Actualizar usuario existente
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarUsuario(
            int id,
            Usuario usuarioActualizado)
        {
            if (id != usuarioActualizado.Id)
            {
                return BadRequest(new
                {
                    mensaje = "El ID de la ruta no coincide con el ID del usuario."
                });
            }


            var usuarioExistente =
                await _context.Usuarios.FindAsync(id);


            if (usuarioExistente == null)
            {
                return NotFound(new
                {
                    mensaje = $"Usuario con ID {id} no encontrado."
                });
            }


            bool correoEnUso = await _context.Usuarios
                .AnyAsync(u =>
                    u.Correo.ToLower() ==
                    usuarioActualizado.Correo.ToLower()
                    &&
                    u.Id != id);


            if (correoEnUso)
            {
                return BadRequest(new
                {
                    mensaje = "El correo electrónico ya está en uso por otro usuario."
                });
            }


            usuarioExistente.Nombre =
                usuarioActualizado.Nombre;

            usuarioExistente.Correo =
                usuarioActualizado.Correo;

            usuarioExistente.FechaDeNacimiento =
                usuarioActualizado.FechaDeNacimiento;


            await _context.SaveChangesAsync();


            return NoContent();
        }


        // DELETE /api/usuarios/{id}
        // Eliminar usuario
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var usuario =
                await _context.Usuarios.FindAsync(id);


            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = $"Usuario con ID {id} no encontrado."
                });
            }


            _context.Usuarios.Remove(usuario);

            await _context.SaveChangesAsync();


            return NoContent();
        }
    }
}
