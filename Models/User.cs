using System.ComponentModel.DataAnnotations;

namespace HospitalBookingSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty; // In real app, hash this!
        public string Role { get; set; } = "Patient"; // Admin, Doctor, Patient
    }
}
