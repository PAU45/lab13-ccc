using lab13.Request;
using lab13.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

using WEBAPIC.Response;

namespace WEBAPIC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductCustomController : ControllerBase
    {
        private readonly StoreContext _context;

        public ProductCustomController(StoreContext context)
        {
            _context = context;
        }

        // Helper Mapper
        private ProductResponse MapToResponse(Products p) =>
            new ProductResponse
            {
                Id = p.IdProducts,
                Name = p.Name,
                Price = p.Price
            };

        // GET: api/ProductCustom/GetAll
        [HttpGet]
        public IEnumerable<ProductResponse> GetAll()
        {
            var products = _context.Products.ToList();
            return products.Select(MapToResponse);
        }

        // GET: api/ProductCustom/GetById
        [HttpGet("{id}")]
        public ActionResult<ProductResponse> GetById(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.IdProducts == id);

            if (product == null)
                return NotFound($"Producto con Id {id} no encontrado.");

            return Ok(MapToResponse(product));
        }

        // POST: api/ProductCustom/Insert
        [HttpPost]
        public IActionResult Insert(ProductRequestInsert request)
        {
            var product = new Products
            {
                Name = request.Name,
                Price = request.Price,
                IsDeleted = false
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = product.IdProducts }, MapToResponse(product));
        }

        // PUT: api/ProductCustom/Update
        [HttpPut("{id}")]
        public IActionResult Update(int id, ProductRequestUpdate request)
        {
            if (id != request.IdProducts)
                return BadRequest("El ID no coincide.");

            var product = _context.Products.FirstOrDefault(p => p.IdProducts == id);

            if (product == null)
                return NotFound($"Producto con Id {id} no encontrado.");

            product.Name = request.Name;
            product.Price = request.Price;

            _context.Products.Update(product);
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/ProductCustom/SoftDelete
        [HttpDelete("{id}")]
        public IActionResult SoftDelete(int id)
        {
            var product = _context.Products
                .IgnoreQueryFilters()
                .FirstOrDefault(p => p.IdProducts == id);

            if (product == null)
                return NotFound($"Producto con Id {id} no encontrado.");

            product.IsDeleted = true;

            _context.Products.Update(product);
            _context.SaveChanges();

            return Ok($"Producto con Id {id} eliminado lógicamente.");
        }
    }
}
