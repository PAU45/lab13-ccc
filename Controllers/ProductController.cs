namespace lab13.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Linq;


    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly StoreContext _context;

        public ProductController(StoreContext context)
        {
            _context = context;
        }

        // ============================
        //          CRUD
        // ============================

        // GET: api/Product/GetAll
        [HttpGet]
        public ActionResult<IEnumerable<Products>> GetAll()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }

        // GET: api/Product/GetById/5
        [HttpGet("{id}")]
        public ActionResult<Products> GetById(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.IdProducts == id);

            if (product == null)
            {
                return NotFound($"Producto con Id {id} no encontrado.");
            }

            return Ok(product);
        }

        // POST: api/Product/Insert
        [HttpPost]
        public ActionResult Insert(Products product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = product.IdProducts }, product);
        }

        // PUT: api/Product/Update/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Products product)
        {
            if (id != product.IdProducts)
            {
                return BadRequest("El ID del producto no coincide.");
            }

            _context.Entry(product).State = EntityState.Modified;
            _context.Entry(product).Property(p => p.IsDeleted).IsModified = false;

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.IdProducts == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // ============================
        //     ELIMINACIÓN LÓGICA
        // ============================

        // DELETE: api/Product/SoftDelete/5
        [HttpDelete("{id}")]
        public IActionResult SoftDelete(int id)
        {
            var product = _context.Products
                .IgnoreQueryFilters()
                .FirstOrDefault(p => p.IdProducts == id);

            if (product == null)
            {
                return NotFound($"Producto con Id {id} no encontrado.");
            }

            product.IsDeleted = true;
            _context.Products.Update(product);
            _context.SaveChanges();

            return Ok($"Producto con Id {id} ha sido eliminado lógicamente.");
        }
    }
