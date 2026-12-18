using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Uye,Veteriner")]
public class PetsController(ClinicContext db, ClinicService service) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private IQueryable<Pet> Allowed()
    {
        if (User.IsInRole("Admin")) return db.Pets;
        if (User.IsInRole("Veteriner")) return db.Pets.Where(p => db.Appointments.Any(a => a.PetId == p.Id && a.Doctor!.UserId == UserId));
        return service.OwnedPets(UserId);
    }

    public async Task<IActionResult> Index() => View(await Allowed().Include(p => p.Owner).ToListAsync());

    [Authorize(Roles = "Uye")]
    public IActionResult Create() => View("Form", new Pet { BirthDate = DateTime.Today });

    [Authorize(Roles = "Admin,Uye")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await Allowed().FirstOrDefaultAsync(p => p.Id == id);
        return item == null ? NotFound() : View("Form", item);
    }

    [Authorize(Roles = "Admin,Uye"), HttpPost]
    public async Task<IActionResult> Save([Bind("Id,Name,Species,Breed,BirthDate,Weight")] Pet form)
    {
        if (form.BirthDate.Date > DateTime.Today || form.BirthDate.Year < 1900) ModelState.AddModelError("BirthDate", "Geçerli bir doğum tarihi giriniz.");
        if (!ModelState.IsValid) return View("Form", form);
        if (form.Id == 0)
        {
            if (!User.IsInRole("Uye")) return Forbid();
            form.OwnerId = UserId;
            db.Pets.Add(form);
        }
        else
        {
            var item = await Allowed().FirstOrDefaultAsync(p => p.Id == form.Id);
            if (item == null) return NotFound();
            item.Name = form.Name;
            item.Species = form.Species;
            item.Breed = form.Breed;
            item.BirthDate = form.BirthDate;
            item.Weight = form.Weight;
        }
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin,Uye"), HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await Allowed().FirstOrDefaultAsync(p => p.Id == id);
        if (pet == null) return NotFound();
        if (await db.Appointments.AnyAsync(a => a.PetId == id) || await db.Vaccines.AnyAsync(v => v.PetId == id))
            TempData["Error"] = "Randevu veya aşı kaydı bulunan hayvan silinemez.";
        else { db.Pets.Remove(pet); await db.SaveChangesAsync(); }
        return RedirectToAction("Index");
    }
}
