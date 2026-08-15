using HMS.API.Data;
using HMS.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Appointments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments()
        {
            return await _context.Appointments.ToListAsync();
        }

        // GET: api/Appointments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Appointment>> GetAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();
            return appointment;
        }

        // POST: api/Appointments/request (Public Guest Access)
        [HttpPost("request")]
        [AllowAnonymous]
        public async Task<ActionResult<Appointment>> RequestAppointment([FromBody] Appointment appointment)
        {
            appointment.Status = "Pending";
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return Ok(appointment);
        }

        // PUT: api/Appointments/5/approve (Approve request, custom fee & auto-patient creation)
        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
        public async Task<IActionResult> ApproveAppointment(int id, [FromBody] ApprovalDto dto)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            // 1. Update Appointment Schedule & Status
            appointment.ConfirmedDateTime = dto.ConfirmedDateTime;
            appointment.Status = "Approved";

            // 2. AUTOMATIC PATIENT CREATION / UPDATE
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.ContactNumber == appointment.PatientContact || 
                                          p.Name.ToLower() == appointment.PatientName.ToLower());

            if (patient == null)
            {
                patient = new Patient
                {
                    Name = appointment.PatientName,
                    ContactNumber = appointment.PatientContact,
                    Age = appointment.PatientAge > 0 ? appointment.PatientAge : 25,
                    Gender = "General",
                    Country = string.IsNullOrWhiteSpace(appointment.Country) ? "India" : appointment.Country,
                    State = appointment.State ?? string.Empty,
                    City = appointment.City ?? string.Empty
                };
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
            }
            else
            {
                if (appointment.PatientAge > 0) patient.Age = appointment.PatientAge;
                if (!string.IsNullOrWhiteSpace(appointment.Country)) patient.Country = appointment.Country;
                if (!string.IsNullOrWhiteSpace(appointment.State)) patient.State = appointment.State;
                if (!string.IsNullOrWhiteSpace(appointment.City)) patient.City = appointment.City;
            }

            // 3. CREATE PENDING BILLING INVOICE WITH DOCTOR'S CUSTOM FEE
            decimal customFee = dto.CustomFee > 0 ? dto.CustomFee : 500.00m;

            var newInvoice = new Billing
            {
                PatientId = patient.Id,
                Amount = customFee,
                PaymentStatus = "Pending",
                DateIssued = DateTime.Now
            };
            _context.Billings.Add(newInvoice);

            await _context.SaveChangesAsync();
            return Ok(appointment);
        }

        // PUT: api/Appointments/5/reject
        [HttpPut("{id}/reject")]
        [Authorize(Roles = "Admin,Doctor,Nurse,Receptionist")]
        public async Task<IActionResult> RejectAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            appointment.Status = "Rejected";
            await _context.SaveChangesAsync();
            return Ok(appointment);
        }

        // DELETE: api/Appointments/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null) return NotFound();

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // Data Transfer Object for Approval & Fee Setting
    public class ApprovalDto
    {
        public DateTime ConfirmedDateTime { get; set; }
        public decimal CustomFee { get; set; } = 500.00m;
    }
}