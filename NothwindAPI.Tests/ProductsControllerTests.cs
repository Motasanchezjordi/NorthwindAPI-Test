using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindAPI.Controllers;
using NorthwindAPI.Models;

namespace NorthwindAPI.Tests
{
    /// <summary>
    /// Conjunto de pruebas unitarias para el controlador de productos (ProductsController).
    /// Utiliza Entity Framework Core InMemory para aislar las pruebas y no afectar la base de datos real.
    /// </summary>
    public class ProductsControllerTests
    {
        /// <summary>
        /// Genera un contexto de base de datos en memoria único para cada prueba.
        /// Inyecta datos semilla necesarios para mantener la integridad referencial.
        /// </summary>
        /// <returns>Instancia configurada de NorthwindContext.</returns>
        private NorthwindContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<NorthwindContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new NorthwindContext(options);

            // Semilla: Categoría base requerida para las pruebas de creación de productos
            context.Categories.Add(new Category { Id = 1, CategoryName = "Bebidas" });
            context.SaveChanges();

            return context;
        }

        /// <summary>
        /// Valida que el endpoint de creación rechace productos sin nombre.
        /// </summary>
        [Fact]
        public async Task PostProduct_ConNombreVacio_RetornaBadRequest()
        {
            // 1. Arrange: Preparar el contexto y el controlador
            var context = GetInMemoryContext();
            var controller = new ProductsController(context);
            var productoInvalido = new Product { ListPrice = 150.00m, CategoryId = 1 }; // Sin ProductName

            // 2. Act: Ejecutar el método
            var result = await controller.PostProduct(productoInvalido);

            // 3. Assert: Validar que el resultado sea un Error 400 (BadRequest)
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        /// <summary>
        /// Valida que el endpoint de creación rechace productos con precio de cero.
        /// </summary>
        [Fact]
        public async Task PostProduct_ConPrecioCero_RetornaBadRequest()
        {
            // 1. Arrange
            var context = GetInMemoryContext();
            var controller = new ProductsController(context);
            var productoInvalido = new Product { ProductName = "Producto Test", ListPrice = 0, CategoryId = 1 };

            // 2. Act
            var result = await controller.PostProduct(productoInvalido);

            // 3. Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        /// <summary>
        /// Valida que el sistema mantenga la integridad referencial rechazando categorías inexistentes.
        /// </summary>
        [Fact]
        public async Task PostProduct_ConCategoriaInvalida_RetornaBadRequest()
        {
            // 1. Arrange
            var context = GetInMemoryContext();
            var controller = new ProductsController(context);
            var productoInvalido = new Product { ProductName = "Producto Test", ListPrice = 99.99m, CategoryId = 999 };

            // 2. Act
            var result = await controller.PostProduct(productoInvalido);

            // 3. Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        /// <summary>
        /// Valida el escenario de éxito al crear un producto con todos sus datos correctos.
        /// </summary>
        [Fact]
        public async Task PostProduct_DatosValidos_RetornaCreated()
        {
            // 1. Arrange
            var context = GetInMemoryContext();
            var controller = new ProductsController(context);
            var productoValido = new Product { ProductName = "Producto Válido", ListPrice = 49.99m, CategoryId = 1 };

            // 2. Act
            var result = await controller.PostProduct(productoValido);

            // 3. Assert: Validar que devuelva un Código 201 (Created)
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        /// <summary>
        /// Valida el mecanismo de seguridad que impide modificar el ID de un producto durante un PUT.
        /// </summary>
        [Fact]
        public async Task PutProduct_IdNoCoincide_RetornaBadRequest()
        {
            // 1. Arrange
            var context = GetInMemoryContext();
            var controller = new ProductsController(context);
            var productoAActualizar = new Product { Id = 99, ProductName = "Producto", ListPrice = 10m, CategoryId = 1 };

            // 2. Act: Se envía a la URL el ID 1, pero el cuerpo trae el ID 99
            var result = await controller.PutProduct(1, productoAActualizar);

            // 3. Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        /// <summary>
        /// Valida que el endpoint de búsqueda retorne un Error 404 al solicitar un producto que no existe.
        /// </summary>
        [Fact]
        public async Task GetProduct_IdInexistente_RetornaNotFound()
        {
            // 1. Arrange
            var context = GetInMemoryContext();
            var controller = new ProductsController(context);

            // 2. Act
            var result = await controller.GetProduct(999);

            // 3. Assert: Validar que devuelva un Código 404 (Not Found)
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}