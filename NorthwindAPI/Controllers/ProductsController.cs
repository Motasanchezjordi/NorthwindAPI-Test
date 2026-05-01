using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindAPI.Models;

namespace NorthwindAPI.Controllers
{
    /// <summary>
    /// Controlador para la gestión de productos.
    /// Implementa operaciones CRUD y validaciones de integridad de datos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly NorthwindContext _context;

        public ProductsController(NorthwindContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene la lista de todos los productos.
        /// REQUERIMIENTO: Incluye la información de la categoría asociada.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Usamos .Include para traer los datos de la categoría (Relación)
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un producto específico por su ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"El producto con ID {id} no existe." });
            }

            return product;
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// REQUERIMIENTO: Valida nombre, precio y existencia de categoría.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            // 1. Validación: El nombre del producto es obligatorio
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                return BadRequest(new { message = "Error: El nombre del producto no puede estar vacío." });
            }

            // 2. Validación: El precio de lista debe ser mayor a cero
            if (product.ListPrice <= 0)
            {
                return BadRequest(new { message = "Error: El precio del producto debe ser un valor positivo mayor a 0." });
            }

            // 3. Validación: La categoría asignada debe existir en la base de datos
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = $"Error: La categoría con ID {product.CategoryId} no es válida o no existe." });
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        /// <summary>
        /// Actualiza la información de un producto existente.
        /// Valida las mismas reglas de negocio que la creación.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            // 1. Validación de seguridad: no se puede modificar el ID
            if (id != product.Id)
            {
                return BadRequest(new { message = "Error: No está permitido modificar el ID de un producto existente" });
            }

            // 2. Validación de negocio: Nombre obligatorio
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                return BadRequest(new { message = "Error: El nombre del producto no puede estar vacío." });
            }

            // 3. Validación de negocio: Precio mayor a cero
            if (product.ListPrice <= 0)
            {
                return BadRequest(new { message = "Error: El precio del producto debe ser mayor a 0." });
            }

            // 4. Validación de integridad: La categoría debe existir
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "No se puede actualizar: La categoría asignada no existe." });
            }

            //Se realiza la acutalización
            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound(new { message = $"El producto con ID {id} ya no existe en la base de datos." });
                }
                throw;
            }

            return NoContent(); 
        }

        /// <summary>
        /// Elimina un producto de la base de datos.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "El producto que intenta eliminar no existe." });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}