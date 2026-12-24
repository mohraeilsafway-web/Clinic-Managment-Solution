using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Clinic_Managment.Contexts
{
    public class ClinicDBContext : DbContext
    {
        public ClinicDBContext (DbContextOptions<ClinicDBContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Clinic> clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> patiants { get; set; }
    }
}
