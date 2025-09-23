using Microsoft.AspNetCore.Mvc;
using MiPrimeraApi.Models;

namespace MiPrimeraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // Simulamos una base de datos en memoria con una lista estática.
        private static readonly List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop Gamer", Price = 1200.50m },
            new Product { Id = 2, Name = "Teclado Mecánico", Price = 150.75m },
            new Product { Id = 3, Name = "Monitor 4K", Price = 450.00m }
        };

        // GET: api/Products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            // Devuelve todos los productos de la lista.
            return Ok(_products);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public ActionResult<Product> GetProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                // Si no se encuentra el producto, devuelve un error 404 Not Found.
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/Products
        [HttpPost]
        public ActionResult<Product> PostProduct(Product product)
        {
            // Asignamos un nuevo ID (para este ejemplo, simplemente tomamos el máximo ID y sumamos 1).
            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);

            // Devolvemos una respuesta 201 Created con la ubicación del nuevo recurso.
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public IActionResult PutProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                // El ID en la URL debe coincidir con el ID del objeto.
                return BadRequest();
            }

            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Actualizamos los datos del producto existente.
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;

            // Devolvemos una respuesta 204 No Content, que indica éxito sin devolver datos.
            return NoContent();
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            _products.Remove(product);

            return NoContent();
        }
    }
}
