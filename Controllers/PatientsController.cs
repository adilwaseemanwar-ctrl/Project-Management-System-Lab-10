using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hospital_Management_System_Lab10_API.Data;
using Hospital_Management_System_Lab10_API.Models;

namespace Hospital_Management_System_Lab10_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PatientsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetPatients() => Ok(await _context.Patients.OrderByDescending(p => p.VisitDate).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            return patient == null ? NotFound("Patient record not found") : Ok(patient);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient(Patient patient)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!IsValidStatus(patient.TreatmentStatus)) return BadRequest("TreatmentStatus must be Admitted, Discharged or UnderTreatment.");
            _context.Patients.Add(patient); await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, Patient updatedPatient)
        {
            if (id != updatedPatient.Id) return BadRequest("ID in URL does not match record ID.");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!IsValidStatus(updatedPatient.TreatmentStatus)) return BadRequest("TreatmentStatus must be Admitted, Discharged or UnderTreatment.");
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound("Patient record not found");
            patient.PatientName = updatedPatient.PatientName; patient.PatientNumber = updatedPatient.PatientNumber;
            patient.DoctorName = updatedPatient.DoctorName; patient.VisitDate = updatedPatient.VisitDate; patient.TreatmentStatus = updatedPatient.TreatmentStatus;
            await _context.SaveChangesAsync(); return Ok(patient);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound("Patient record not found");
            _context.Patients.Remove(patient); await _context.SaveChangesAsync();
            return Ok("Patient record deleted successfully");
        }

        private static bool IsValidStatus(string status) => new[] { "Admitted", "Discharged", "UnderTreatment" }.Contains(status, StringComparer.OrdinalIgnoreCase);
    }
}
