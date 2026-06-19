using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica8.Data;
using Practica8.Models;

namespace Practica8.Controllers
{
    [ApiController]
    [Route("api/productos")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.Include(p => p.Proveedor).Include(p => p.Categoria).ToListAsync();
        }

        // GET: api/productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await _context.Productos.Include(p => p.Proveedor).Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return NotFound();

            return producto;
        }

        // POST: api/productos
        [HttpPost]
        public async Task<ActionResult<Producto>> CrearProducto(Producto producto)
        {
            _context.Productos.Add(producto);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
        }

        // PUT: api/productos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto( int id, Producto producto)
        {
            if (id != producto.Id)
                return BadRequest();

            _context.Entry(producto).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound();

            _context.Productos.Remove(producto);

            await _context.SaveChangesAsync();

            return NoContent();
        }
        // GET: api/productos/estadisticas
        [HttpGet("estadisticas")]
        public async Task<IActionResult> ObtenerEstadisticas()
        {
            var productos = await _context.Productos.Include(p => p.Proveedor).Include(p => p.Categoria).ToListAsync();

            if (!productos.Any())
            {
                return NotFound("No existen productos registrados.");
            }

            var productoMayorPrecio = productos.OrderByDescending(p => p.Precio).First();

            var productoMenorPrecio = productos.OrderBy(p => p.Precio).First();

            var sumaTotal = productos.Sum(p => p.Precio);

            var precioPromedio = productos.Average(p => p.Precio);


            return Ok(new
            {
                ProductoMayorPrecio = new
                {
                    productoMayorPrecio.Id,
                    productoMayorPrecio.Nombre,
                    productoMayorPrecio.Precio
                },

                ProductoMenorPrecio = new
                {
                    productoMenorPrecio.Id,
                    productoMenorPrecio.Nombre,
                    productoMenorPrecio.Precio
                },

                SumaTotalPrecios = sumaTotal,
                PrecioPromedio = precioPromedio
            });
        }
        // GET: api/productos/categoria/5
        [HttpGet("categoria/{id}")]
        public async Task<IActionResult> ObtenerProductosPorCategoria(int id)
        {
            var productos = await _context.Productos.Include(p => p.Proveedor).Include(p => p.Categoria).Where(p => p.IdCategoria == id).ToListAsync();

            if (!productos.Any())
            {
                return NotFound("No existen productos para esta categoría.");
            }

            return Ok(productos.Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Precio,
                p.Stock,
                p.IdProveedor,
                p.IdCategoria
            }));
        }
        // GET: api/productos/proveedor/5
        [HttpGet("proveedor/{id}")]
        public async Task<IActionResult> ObtenerProductosPorProveedor(int id)
        {
            var productos = await _context.Productos.Include(p => p.Proveedor).Include(p => p.Categoria).Where(p => p.IdProveedor == id).ToListAsync();

            if (!productos.Any())
            {
                return NotFound("No existen productos para este proveedor.");
            }

            return Ok(productos.Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Precio,
                p.Stock,
                p.IdProveedor,
                p.IdCategoria
            }));
        }
        // GET: api/productos/total
        [HttpGet("total")]
        public async Task<IActionResult> ObtenerCantidadProductos()
        {
            var cantidad = await _context.Productos.CountAsync();

            return Ok(new
            {
                CantidadTotal = cantidad
            });
        }
    }
}