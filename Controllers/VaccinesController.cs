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
public class VaccinesController(ClinicContext db, ClinicService service) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private IQueryable<Pet> AllowedPets()
    {
        if (User.IsInRole("Admin")) return db.Pets;
        if (User.IsInRole("Veteriner")) return db.Pets.Where(p => db.Appointments.Any(a => a.PetId == p.Id && a.Doctor!.UserId == UserId && a.Status == "Tamamlandı"));
        return service.OwnedPets(UserId);
    }

    private IQueryable<Vaccine> Allowed() => User.IsInRole("Uye")
        ? service.OwnedVaccines(UserId).Include(v => v.Pet)
        : db.Vaccines.Include(v => v.Pet).Where(v => AllowedPets().Any(p => p.Id == v.PetId));

    public async Task<IActionResult> Index() => View(await Allowed().OrderBy(v => v.NextDate).ToListAsync());

    private async Task<IActionResult> Form(Vaccine vaccine)
    {
        ViewBag.Pets = new SelectList(await AllowedPets().Select(p => new { p.Id, Label = p.Name + " (" + p.Owner!.Email + ")" }).ToListAsync(), "Id", "Label", vaccine.PetId);
        return View("Form", vaccine);
    }
    [Authorize(Roles = "Admin,Veteriner")]
    public Task<IActionResult> Create() => Form(new Vaccine { GivenDate = DateTime.Today, NextDate = DateTime.Today.AddYears(1) });

    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Edit(int id)
    {
        var vaccine = await Allowed().FirstOrDefaultAsync(v => v.Id == id);
        return vaccine == null ? NotFound() : await Form(vaccine);
    }

    [Authorize(Roles = "Admin,Veteriner"), HttpPost]
    public async Task<IActionResult> Save([Bind("Id,PetId,Name,GivenDate,NextDate")] Vaccine form)
    {
        if (!await AllowedPets().AnyAsync(p => p.Id == form.PetId)) ModelState.AddModelError("PetId", "Geçerli bir hayvan seçiniz.");
        if (form.NextDate.Date <= form.GivenDate.Date || form.GivenDate.Date > DateTime.Today || form.GivenDate.Year < 1900)
            ModelState.AddModelError("NextDate", "Aşı tarihi geçmişte veya bugün, sonraki doz daha ileri tarihte olmalıdır.");
        if (!ModelState.IsValid) return await Form(form);
        if (form.Id == 0) db.Vaccines.Add(form);
        else
        {
            var item = await Allowed().FirstOrDefaultAsync(v => v.Id == form.Id);
            if (item == null) return NotFound();
            item.PetId = form.PetId;
            item.Name = form.Name;
            item.GivenDate = form.GivenDate;
            item.NextDate = form.NextDate;
        }
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin,Veteriner"), HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await Allowed().FirstOrDefaultAsync(v => v.Id == id);
        if (item == null) return NotFound();
        db.Vaccines.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}
