using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Linq;

namespace lab13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly StoreContext _context;

        public InvoiceController(StoreContext context)
        {
            _context = context;
        }

        // ============================
        //  Búsqueda por nombre cliente
        // ============================

        // GET: api/Invoice/GetInvoicesByCustomerName
        [HttpGet]
        public ActionResult<IEnumerable<Invoices>> GetInvoicesByCustomerName([FromQuery] string? customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                return BadRequest("El nombre del cliente es obligatorio para esta búsqueda.");
            }

            var query = _context.Invoices
                .Include(i => i.Customer)
                .Where(i =>
                    i.Customer.FirstName.ToLower().Contains(customerName.ToLower()) ||
                    i.Customer.LastName.ToLower().Contains(customerName.ToLower())
                )
                .OrderByDescending(i => i.Customer.FirstName);

            var invoices = query.ToList();

            if (!invoices.Any())
            {
                return NotFound($"No se encontraron facturas para clientes con el nombre '{customerName}'.");
            }

            return Ok(invoices);
        }

        // ============================
        //   Búsqueda por factura (Paso 14)
        // ============================

        // GET: api/Invoice/GetDetailsByInvoiceNumber
        [HttpGet]
        public ActionResult<IEnumerable<Details>> GetDetailsByInvoiceNumber([FromQuery] string? invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
            {
                return BadRequest("El número de factura es obligatorio para esta búsqueda.");
            }

            var query = _context.Details
                .Include(d => d.Invoice)
                    .ThenInclude(i => i.Customer)
                .Where(d => d.Invoice.InvoiceNumber.ToLower().Contains(invoiceNumber.ToLower()))
                .OrderBy(d => d.Invoice.Customer.FirstName)
                .ThenBy(d => d.Invoice.InvoiceNumber);

            var details = query.ToList();

            if (!details.Any())
            {
                return NotFound($"No se encontraron detalles para la factura '{invoiceNumber}'.");
            }

            return Ok(details);
        }
    }
}
