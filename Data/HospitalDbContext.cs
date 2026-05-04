using Microsoft.EntityFrameworkCore;
using PatientAPI.Models;

namespace PatientAPI.Data;

public class HospitalDbContext : DbContext
{
    public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data (initial data når database oprettes)
        modelBuilder.Entity<Patient>().HasData(
            new Patient
            {
                Id = 1,
                Name = "Anders Hansen",
                DateOfBirth = new DateTime(1990, 5, 12),
                PhoneNumber = "12345678"
            },
            new Patient
            {
                Id = 2,
                Name = "Marie Jensen",
                DateOfBirth = new DateTime(1985, 8, 23),
                PhoneNumber = "87654321"
            },
            new Patient
            {
                Id = 3,
                Name = "Peter Larsen",
                DateOfBirth = new DateTime(2010, 3, 15),
                PhoneNumber = null
            }
        );
    }
}