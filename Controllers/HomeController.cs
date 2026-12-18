using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers;

public class HomeController(ClinicContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Clinic = await db.Clinics.FirstAsync();
        return View(await db.Services.ToListAsync());
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public IActionResult Admin() => View();
}
