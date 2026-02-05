using System.Security.Claims;
using HospitalBookingSystem.Data;
using HospitalBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalBookingSystem.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly HospitalDbContext _context;

        public AppointmentsController(HospitalDbContext context)
        {
            _context = context;
        }

        // GET: Appointments
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst("UserId")?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Admin")
            {
                var allAppointments = await _context.Appointments.Include(a => a.Doctor).ToListAsync();
                return View(allAppointments);
            }
            else if (role == "Doctor")
            {
                // In a real app, filtering by doctor ID would rely on linking User to Doctor entity
                // For simplicity, we show all or just mock filtering
                return View(await _context.Appointments.Include(a => a.Doctor).ToListAsync()); 
            }
            else // Patient
            {
                if (userId == null) return RedirectToAction("Login", "Account");
                int uId = int.Parse(userId);
                // Assuming PatientId matches UserId for simplicity in this mini-project
                var myAppointments = await _context.Appointments
                    .Include(a => a.Doctor)
                    .Where(a => a.PatientId == uId)
                    .ToListAsync();
                return View(myAppointments);
            }
        }

        // GET: Appointments/Create
        public IActionResult Create()
        {
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "Name");
            return View();
        }

        // POST: Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DoctorId,AppointmentDate")] Appointment appointment)
        {
            var userId = User.FindFirst("UserId")?.Value;
            if (userId != null)
            {
                appointment.PatientId = int.Parse(userId);
                appointment.PatientName = User.Identity?.Name ?? "Unknown"; // Capture name
                appointment.Status = "Confirmed"; // Auto confirm for now

                _context.Add(appointment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "Name", appointment.DoctorId);
            return View(appointment);
        }
    }
}
