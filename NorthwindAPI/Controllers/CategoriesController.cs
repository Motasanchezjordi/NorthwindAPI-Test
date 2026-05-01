using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindAPI.Models;

namespace NorthwindAPI.Controllers
{
    /// <summary>
    /// Controlador para la gestión de categorías de productos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly NorthwindContext _context;

        public CategoriesController(NorthwindContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene el listado completo de categorías disponibles.
        /// </summary>
        /// <returns>Una lista de objetos de tipo Category.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        /// <summary>
        /// Obtiene una categoría específica mediante su identificador único.
        /// </summary>
        /// <param name="id">ID de la categoría a consultar.</param>
        /// <returns>El objeto Category solicitado o una respuesta 404 si no existe.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    status = 404,
                    message = $"La categoría con el ID {id} no existe en el sistema."
                });
            }

            return category;
        }
    }
}