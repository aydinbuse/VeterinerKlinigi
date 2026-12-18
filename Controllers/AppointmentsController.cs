using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Uye,Veteriner")]
public class AppointmentsController(ClinicContext db, ClinicService service) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private IQueryable<Appointment> Allowed()
    {
        var items = service.Appointments();
        if (User.IsInRole("Admin")) return items;
        if (User.IsInRole("Veteriner")) return items.Where(a => a.Doctor!.UserId == UserId);
        return items.Where(a => a.Pet!.OwnerId == UserId);
    }

    public async Task<IActionResult> Index() => View(await Allowed().OrderByDescending(a => a.Start).ToListAsync());

    private async Task<IActionResult> Form(AppointmentForm form)
    {
        var pets = db.Pets.AsQueryable();
        if (!User.IsInRole("Admin")) pets = service.OwnedPets(UserId);
        ViewBag.Pets = new SelectList(await pets.Select(p => new { p.Id, Label = p.Name + " (" + p.Owner!.Email + ")" }).ToListAsync(), "Id", "Label", form.PetId);
        ViewBag.Services = new SelectList(await db.Services.ToListAsync(), "Id", "Name", form.ServiceId);
        ViewBag.Doctors = new SelectList(await db.Doctors.ToListAsync(), "Id", "Name", form.DoctorId);
        return View("Form", form);
    }

    [Authorize(Roles = "Admin,Uye")]
    public Task<IActionResult> Create() => Form(new AppointmentForm());

    [Authorize(Roles = "Admin,Uye")]
    public async Task<IActionResult> Edit(int id)
    {
        var a = await Allowed().FirstOrDefaultAsync(a => a.Id == id);
        if (a == null) return NotFound();
        if (a.Status != "Bekliyor") return Forbid();
        return await Form(new AppointmentForm { Id = a.Id, PetId = a.PetId, ServiceId = a.ServiceId, DoctorId = a.DoctorId, Start = a.Start });
    }

    [Authorize(Roles = "Admin,Uye"), HttpPost]
    public async Task<IActionResult> Save(AppointmentForm form)
    {
        if (!ModelState.IsValid) return await Form(form);
        var result = await service.SaveAppointment(form, UserId, User.IsInRole("Admin"));
        if (result.Error != null)
        {
            ModelState.AddModelError("", result.Error);
            return await Form(form);
        }
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin,Veteriner"), HttpPost]
    public async Task<IActionResult> Decide(int id, string decision)
    {
        var a = await Allowed().FirstOrDefaultAsync(a => a.Id == id);
        if (a == null) return NotFound();
        if (a.Status != "Bekliyor" || (decision != "Onaylandı" && decision != "Reddedildi")) return BadRequest();
        a.Status = decision;
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Veteriner"), HttpPost]
    public async Task<IActionResult> Complete(int id)
    {
        var a = await Allowed().FirstOrDefaultAsync(a => a.Id == id);
        if (a == null) return NotFound();
        if (a.Status != "Onaylandı") return BadRequest();
        a.Status = "Tamamlandı";
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Veteriner"), HttpPost]
    public async Task<IActionResult> Note(int id, string examNote)
    {
        var a = await Allowed().FirstOrDefaultAsync(a => a.Id == id);
        if (a == null) return NotFound();
        if (a.Status != "Tamamlandı") return BadRequest();
        if (string.IsNullOrWhiteSpace(examNote) || examNote.Length > 1000)
        {
            TempData["Error"] = "Muayene notu 1-1000 karakter olmalıdır.";
            return RedirectToAction("Index");
        }
        a.ExamNote = examNote;
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin,Uye"), HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await Allowed().FirstOrDefaultAsync(a => a.Id == id);
        if (a == null) return NotFound();
        if (!User.IsInRole("Admin") && a.Status != "Bekliyor") return Forbid();
        db.Appointments.Remove(a);
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}
