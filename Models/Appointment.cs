using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalBookingSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty; // Simplified for display
        
        public int DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public Doctor? Doctor { get; set; }
        
        [Required]
        public DateTime AppointmentDate { get; set; }
        
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled
    }
}
