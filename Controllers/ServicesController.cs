using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class ServicesController(ClinicContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Services.ToListAsync());
    public IActionResult Create() => View("Form", new Service());
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Services.FindAsync(id);
        return item == null ? NotFound() : View("Form", item);
    }
    [HttpPost]
    public async Task<IActionResult> Save(Service form)
    {
        if (!ModelState.IsValid) return View("Form", form);
        if (form.Id == 0) db.Services.Add(form);
        else
        {
            var item = await db.Services.FindAsync(form.Id);
            if (item == null) return NotFound();
            item.Name = form.Name;
            item.DurationMinutes = form.DurationMinutes;
            item.Price = form.Price;
        }
        await db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Services.FindAsync(id);
        if (item == null) return NotFound();
        if (await db.Appointments.AnyAsync(a => a.ServiceId == id)) TempData["Error"] = "Randevusu bulunan hizmet silinemez.";
        else { db.Services.Remove(item); await db.SaveChangesAsync(); }
        return RedirectToAction("Index");
    }
}
