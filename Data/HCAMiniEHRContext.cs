using Microsoft.EntityFrameworkCore;
using HCAMiniProject.Models;

namespace HCAMiniProject.Data
{
    public class HCAMiniEHRContext : DbContext
    {
        public HCAMiniEHRContext(DbContextOptions<HCAMiniEHRContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<LabOrder> LabOrders { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Healthcare");

            // Additional configuration if needed
            modelBuilder.Entity<Patient>().ToTable("Patient", "Healthcare");
            modelBuilder.Entity<Appointment>().ToTable("Appointment", "Healthcare");
            modelBuilder.Entity<LabOrder>().ToTable("LabOrder", "Healthcare");
            modelBuilder.Entity<AuditLog>().ToTable("AuditLog", "Healthcare");
        }
    }
}
