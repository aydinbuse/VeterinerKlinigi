using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class AccountForm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
}

public class DoctorForm
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(150)] public string Specialty { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [DataType(DataType.Password)] public string? Password { get; set; }
    [DataType(DataType.Time)] public TimeOnly StartsAt { get; set; } = new(9, 0);
    [DataType(DataType.Time)] public TimeOnly EndsAt { get; set; } = new(17, 0);
    public bool WorksSaturday { get; set; }
    public int[] ServiceIds { get; set; } = [];
}

public class AppointmentForm
{
    public int Id { get; set; }
    [Range(1, int.MaxValue)] public int PetId { get; set; }
    [Range(1, int.MaxValue)] public int ServiceId { get; set; }
    [Range(1, int.MaxValue)] public int DoctorId { get; set; }
    [Required, DataType(DataType.DateTime)] public DateTime Start { get; set; } = DateTime.Today.AddDays(1).AddHours(10);
}

public record TimeSlot(int DoctorId, string DoctorName, DateTime Start);
public record VaccineDto(string PetName, string Name, DateTime GivenDate, DateTime NextDate);
public record AppointmentDto(int Id, int PetId, int ServiceId, int DoctorId, DateTime Start, int DurationMinutes, decimal Price, string Status);

public record ReportDto(string Hizmet, int RandevuSayisi, decimal Ciro);
