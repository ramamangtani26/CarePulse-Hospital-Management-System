using HMS.API.Data;
using HMS.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BillingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Billing (Retrieve all invoices)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Billing>>> GetInvoices()
        {
            return await _context.Billings.ToListAsync();
        }

        // GET: api/Billing/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Billing>> GetInvoice(int id)
        {
            var invoice = await _context.Billings.FindAsync(id);
            if (invoice == null) return NotFound();
            return invoice;
        }

        // POST: api/Billing (Create a new invoice)
        [HttpPost]
        [Authorize(Roles = "Admin,Billing")]
        public async Task<ActionResult<Billing>> CreateInvoice([FromBody] Billing billing)
        {
            _context.Billings.Add(billing);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetInvoice), new { id = billing.Id }, billing);
        }

        // PUT: api/Billing/5/pay (Mark an invoice as Paid)
        [HttpPut("{id}/pay")]
        [Authorize(Roles = "Admin,Billing,Receptionist")]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var invoice = await _context.Billings.FindAsync(id);
            if (invoice == null) return NotFound();

            invoice.PaymentStatus = "Paid";
            await _context.SaveChangesAsync();

            return Ok(invoice);
        }

        // PUT: api/Billing/5 (Update entire invoice details)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Billing")]
        public async Task<IActionResult> UpdateInvoice(int id, [FromBody] Billing billing)
        {
            if (id != billing.Id) return BadRequest();

            _context.Entry(billing).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Billing/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var invoice = await _context.Billings.FindAsync(id);
            if (invoice == null) return NotFound();

            _context.Billings.Remove(invoice);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}