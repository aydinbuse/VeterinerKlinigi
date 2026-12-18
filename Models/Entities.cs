using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models;

public class ApplicationUser : IdentityUser { }

public class Clinic
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [DataType(DataType.Time)] public TimeOnly OpensAt { get; set; }
    [DataType(DataType.Time)] public TimeOnly ClosesAt { get; set; }
    public bool SaturdayOpen { get; set; }
}

public class Service
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Range(5, 480)] public int DurationMinutes { get; set; }
    [Range(0, 100000)] public decimal Price { get; set; }
}

public class Doctor
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(150)] public string Specialty { get; set; } = "";
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [DataType(DataType.Time)] public TimeOnly StartsAt { get; set; }
    [DataType(DataType.Time)] public TimeOnly EndsAt { get; set; }
    public bool WorksSaturday { get; set; }
    public List<Service> Services { get; set; } = new();
}

public class Pet
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, StringLength(80)] public string Species { get; set; } = "";
    [Required, StringLength(80)] public string Breed { get; set; } = "";
    [DataType(DataType.Date)] public DateTime BirthDate { get; set; }
    [Range(0.01, 500)] public double Weight { get; set; }
    public string OwnerId { get; set; } = "";
    public ApplicationUser? Owner { get; set; }
}

public class Vaccine
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet? Pet { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [DataType(DataType.Date)] public DateTime GivenDate { get; set; }
    [DataType(DataType.Date)] public DateTime NextDate { get; set; }
}

public class Appointment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet? Pet { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public int ServiceId { get; set; }
    public Service? Service { get; set; }
    public DateTime Start { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = "Bekliyor";
    [StringLength(1000)] public string? ExamNote { get; set; }
}
