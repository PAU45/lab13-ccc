using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Linq;

namespace lab13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly StoreContext _context;

        public CustomerController(StoreContext context)
        {
            _context = context;
        }

        // ============================
        //          CRUD
        // ============================

        // GET: api/Customer/GetAll
        [HttpGet]
        public ActionResult<IEnumerable<Customers>> GetAll()
        {
            var customers = _context.Customers.ToList();
            return Ok(customers);
        }

        // GET: api/Customer/GetById/5
        [HttpGet("{id}")]
        public ActionResult<Customers> GetById(int id)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.IdCustomers == id);

            if (customer == null)
            {
                return NotFound($"Cliente con Id {id} no encontrado.");
            }

            return Ok(customer);
        }

        // POST: api/Customer/Insert
        [HttpPost]
        public ActionResult Insert(Customers customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = customer.IdCustomers }, customer);
        }

        // PUT: api/Customer/Update/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Customers customer)
        {
            if (id != customer.IdCustomers)
            {
                return BadRequest("El ID del cliente no coincide.");
            }

            _context.Entry(customer).State = EntityState.Modified;
            _context.Entry(customer).Property(c => c.IsDeleted).IsModified = false;

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Customers.Any(e => e.IdCustomers == id))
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

        // DELETE: api/Customer/SoftDelete/5
        [HttpDelete("{id}")]
        public IActionResult SoftDelete(int id)
        {
            var customer = _context.Customers
                .IgnoreQueryFilters()
                .FirstOrDefault(c => c.IdCustomers == id);

            if (customer == null)
            {
                return NotFound($"Cliente con Id {id} no encontrado.");
            }

            customer.IsDeleted = true;
            _context.Customers.Update(customer);
            _context.SaveChanges();

            return Ok($"Cliente con Id {id} ha sido eliminado lógicamente.");
        }

        // ============================
        //     BÚSQUEDA AVANZADA
        // ============================

        // GET: api/Customer/SearchCustomers
        [HttpGet]
        public ActionResult<IEnumerable<Customers>> SearchCustomers([FromQuery] string? searchString)
        {
            IQueryable<Customers> query = _context.Customers;

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string searchLower = searchString.ToLower();

                query = query.Where(c =>
                    c.FirstName.ToLower().Contains(searchLower) ||
                    c.LastName.ToLower().Contains(searchLower) ||
                    c.DocumentNumber.ToLower().Contains(searchLower)
                );
            }

            query = query.OrderByDescending(c => c.LastName);

            var customers = query.ToList();

            if (!customers.Any())
            {
                return NotFound("No se encontraron clientes con los criterios de búsqueda.");
            }

            return Ok(customers);
        }
    }
}
