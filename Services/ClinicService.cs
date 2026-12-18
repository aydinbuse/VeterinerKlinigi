using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class ClinicService(ClinicContext db)
{
    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul"));

    public IQueryable<Appointment> Appointments() => db.Appointments.Include(a => a.Pet).Include(a => a.Doctor).Include(a => a.Service);

    public IQueryable<Pet> OwnedPets(string ownerId) => db.Pets.Where(p => p.OwnerId == ownerId);

    public IQueryable<Vaccine> OwnedVaccines(string ownerId) => db.Vaccines.Where(v => v.Pet!.OwnerId == ownerId);

    public async Task<List<VaccineDto>> Vaccines(string ownerId, string petName)
    {
        var name = petName.ToLower();
        return await OwnedVaccines(ownerId).Where(v => v.Pet!.Name.ToLower() == name)
            .OrderBy(v => v.NextDate).Select(v => new VaccineDto(v.Pet!.Name, v.Name, v.GivenDate, v.NextDate)).ToListAsync();
    }

    public async Task<bool> OwnsPet(string ownerId, string petName) =>
        await OwnedPets(ownerId).AnyAsync(p => p.Name.ToLower() == petName.ToLower());

    private static bool InHours(Clinic clinic, Doctor doctor, DateTime start, int minutes)
    {
        if (start.DayOfWeek == DayOfWeek.Sunday) return false;
        if (start.DayOfWeek == DayOfWeek.Saturday && (!clinic.SaturdayOpen || !doctor.WorksSaturday)) return false;
        var end = start.AddMinutes(minutes);
        return end.Date == start.Date && TimeOnly.FromDateTime(start) >= clinic.OpensAt &&
            TimeOnly.FromDateTime(end) <= clinic.ClosesAt && TimeOnly.FromDateTime(start) >= doctor.StartsAt &&
            TimeOnly.FromDateTime(end) <= doctor.EndsAt;
    }

    public async Task<List<TimeSlot>> AvailableTimes(int serviceId, DateTime date)
    {
        var clinic = await db.Clinics.FirstAsync();
        var service = await db.Services.FindAsync(serviceId);
        if (service == null || date.Date < Now.Date) return [];
        var doctors = await db.Doctors.Where(d => d.Services.Any(s => s.Id == serviceId)).ToListAsync();
        var day = date.Date;
        var tomorrow = day.AddDays(1);
        var existing = await db.Appointments.Where(a => a.Start >= day && a.Start < tomorrow && a.Status != "Reddedildi").ToListAsync();
        var slots = new List<TimeSlot>();
        foreach (var doctor in doctors)
        {
            for (var start = day.Add(clinic.OpensAt.ToTimeSpan()); start < day.Add(clinic.ClosesAt.ToTimeSpan()); start = start.AddMinutes(15))
            {
                var end = start.AddMinutes(service.DurationMinutes);
                if (start > Now && InHours(clinic, doctor, start, service.DurationMinutes) &&
                    !existing.Any(a => a.DoctorId == doctor.Id && a.Start < end && a.Start.AddMinutes(a.DurationMinutes) > start))
                    slots.Add(new TimeSlot(doctor.Id, doctor.Name, start));
            }
        }
        return slots.OrderBy(s => s.Start).ThenBy(s => s.DoctorName).ToList();
    }

    public async Task<(Appointment? Appointment, string? Error)> SaveAppointment(AppointmentForm input, string userId, bool admin = false)
    {
        if (input.Start <= Now)
            return (null, "Randevu tarihi ileri bir tarih olmalıdır.");
        var pet = await db.Pets.FirstOrDefaultAsync(p => p.Id == input.PetId && (admin || p.OwnerId == userId));
        if (pet == null) return (null, "Evcil hayvan bulunamadı.");
        var service = await db.Services.FindAsync(input.ServiceId);
        var doctor = await db.Doctors.Include(d => d.Services).FirstOrDefaultAsync(d => d.Id == input.DoctorId);
        if (service == null || doctor == null || !doctor.Services.Any(s => s.Id == service.Id))
            return (null, "Hekim seçilen hizmeti vermiyor.");
        var clinic = await db.Clinics.FirstAsync();
        if (!InHours(clinic, doctor, input.Start, service.DurationMinutes))
            return (null, "Seçilen saat kliniğin veya hekimin çalışma saatlerine uygun değil.");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var end = input.Start.AddMinutes(service.DurationMinutes);
        var day = input.Start.Date;
        var next = day.AddDays(1);
        var existing = await db.Appointments.Where(a => a.Id != input.Id && a.Status != "Reddedildi" &&
            a.Start >= day && a.Start < next && (a.DoctorId == doctor.Id || a.PetId == pet.Id)).ToListAsync();
        if (existing.Any(a => a.Start < end && a.Start.AddMinutes(a.DurationMinutes) > input.Start))
            return (null, "Hekimin veya evcil hayvanın bu saat aralığında başka bir randevusu var.");
        Appointment? appointment;
        if (input.Id == 0)
        {
            appointment = new Appointment();
            db.Appointments.Add(appointment);
        }
        else
        {
            appointment = await db.Appointments.Include(a => a.Pet).FirstOrDefaultAsync(a => a.Id == input.Id && (admin || a.Pet!.OwnerId == userId));
            if (appointment == null || appointment.Status != "Bekliyor") return (null, "Yalnızca bekleyen randevular düzenlenebilir.");
        }
        appointment.PetId = pet.Id;
        appointment.ServiceId = service.Id;
        appointment.DoctorId = doctor.Id;
        appointment.Start = input.Start;
        appointment.DurationMinutes = service.DurationMinutes;
        appointment.Price = service.Price;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return (appointment, null);
    }

    public static AppointmentDto ToDto(Appointment a) => new(a.Id, a.PetId, a.ServiceId, a.DoctorId, a.Start, a.DurationMinutes, a.Price, a.Status);
}
