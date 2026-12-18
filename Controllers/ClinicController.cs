using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class ClinicController(ClinicContext db) : Controller
{
    public async Task<IActionResult> Edit() => View(await db.Clinics.FirstAsync());

    [HttpPost]
    public async Task<IActionResult> Edit(Clinic form)
    {
        if (form.OpensAt >= form.ClosesAt) ModelState.AddModelError("", "Kapanış saati açılıştan sonra olmalıdır.");
        if (!ModelState.IsValid) return View(form);
        var clinic = await db.Clinics.FirstAsync();
        clinic.Name = form.Name;
        clinic.OpensAt = form.OpensAt;
        clinic.ClosesAt = form.ClosesAt;
        clinic.SaturdayOpen = form.SaturdayOpen;
        await db.SaveChangesAsync();
        return RedirectToAction("Admin", "Home");
    }
}
