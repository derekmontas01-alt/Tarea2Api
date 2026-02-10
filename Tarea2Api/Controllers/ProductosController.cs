using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tarea2Api.Data;
using Tarea2Api.DTOs;
using Tarea2Api.Models;

namespace Tarea2Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductos()
        {
          
            var listaEntidad = await _context.Productos.ToListAsync();

          
            var listaDto = listaEntidad.Select(p => new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock
            }).ToList();

            return Ok(listaDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDto>> GetProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

        
            var dto = new ProductoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                Stock = producto.Stock
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<ProductoDto>> PostProducto(ProductoDto productoDto)
        {
          
            var entidad = new Producto
            {
                Nombre = productoDto.Nombre,
                Descripcion = productoDto.Descripcion,
                Precio = productoDto.Precio,
                Stock = productoDto.Stock
            };

            _context.Productos.Add(entidad);
            await _context.SaveChangesAsync();

          
            productoDto.Id = entidad.Id;

            return CreatedAtAction(nameof(GetProducto), new { id = entidad.Id }, productoDto);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, ProductoDto productoDto)
        {
            if (id != productoDto.Id)
            {
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");
            }

            var entidad = await _context.Productos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound();
            }

            entidad.Nombre = productoDto.Nombre;
            entidad.Descripcion = productoDto.Descripcion;
            entidad.Precio = productoDto.Precio;
            entidad.Stock = productoDto.Stock;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}