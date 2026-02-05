using HospitalBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalBookingSystem.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "password", Role = "Admin" }
            );

            // Seed some Doctors
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. Smith", Specialization = "Cardiologist", Availability = "10:00 AM - 02:00 PM" },
                new Doctor { Id = 2, Name = "Dr. Emily", Specialization = "Pediatrician", Availability = "09:00 AM - 01:00 PM" }
            );
        }
    }
}
