using System.ComponentModel.DataAnnotations;

namespace HospitalBookingSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Availability { get; set; } = "9 AM - 5 PM";
    }
}
