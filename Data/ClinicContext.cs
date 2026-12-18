using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class ClinicContext(DbContextOptions<ClinicContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Vaccine> Vaccines => Set<Vaccine>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Doctor>().HasIndex(d => d.UserId).IsUnique();
        builder.Entity<Doctor>().HasMany(d => d.Services).WithMany();
        builder.Entity<Appointment>().HasOne(a => a.Pet).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Appointment>().HasOne(a => a.Doctor).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Appointment>().HasOne(a => a.Service).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Vaccine>().HasOne(v => v.Pet).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
