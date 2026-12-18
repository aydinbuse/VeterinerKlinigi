using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class ApiController(ClinicContext db, ClinicService service) : ControllerBase
{
    [HttpGet("uygun-saatler")]
    public async Task<IActionResult> Available(int hizmetId, DateTime tarih)
    {
        if (tarih.Date < ClinicService.Now.Date || tarih == default) return BadRequest(new { hata = "Geçerli bir tarih giriniz." });
        if (!await db.Services.AnyAsync(s => s.Id == hizmetId)) return NotFound();
        return Ok(await service.AvailableTimes(hizmetId, tarih));
    }

    [Authorize(Roles = "Uye")]
    [HttpGet("asilar")]
    public async Task<IActionResult> Vaccines(string hayvanAdi)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!await service.OwnsPet(id, hayvanAdi)) return NotFound();
        return Ok(await service.Vaccines(id, hayvanAdi));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("rapor")]
    public async Task<IActionResult> Report()
    {
        var rows = await db.Appointments.Where(a => a.Status == "Tamamlandı")
            .Select(a => new { Hizmet = a.Service!.Name, a.Price }).ToListAsync();
        return Ok(rows.GroupBy(a => a.Hizmet).Select(g => new ReportDto(g.Key, g.Count(), g.Sum(a => a.Price))));
    }
}
