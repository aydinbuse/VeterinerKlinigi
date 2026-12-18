using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class DoctorsController(ClinicContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Doctors.Include(d => d.User).Include(d => d.Services).ToListAsync());

    private async Task<IActionResult> Form(DoctorForm form)
    {
        ViewBag.Services = new MultiSelectList(await db.Services.ToListAsync(), "Id", "Name", form.ServiceIds);
        return View("Form", form);
    }

    public Task<IActionResult> Create() => Form(new DoctorForm());

    public async Task<IActionResult> Edit(int id)
    {
        var d = await db.Doctors.Include(d => d.User).Include(d => d.Services).FirstOrDefaultAsync(d => d.Id == id);
        if (d == null) return NotFound();
        return await Form(new DoctorForm { Id = d.Id, Name = d.Name, Specialty = d.Specialty, Email = d.User!.Email!,
            StartsAt = d.StartsAt, EndsAt = d.EndsAt, WorksSaturday = d.WorksSaturday, ServiceIds = d.Services.Select(s => s.Id).ToArray() });
    }

    [HttpPost]
    public async Task<IActionResult> Save(DoctorForm form)
    {
        if (form.StartsAt >= form.EndsAt) ModelState.AddModelError("", "Bitiş saati başlangıçtan sonra olmalıdır.");
        var selected = await db.Services.Where(s => form.ServiceIds.Contains(s.Id)).ToListAsync();
        if (selected.Count == 0 || selected.Count != form.ServiceIds.Distinct().Count()) ModelState.AddModelError("ServiceIds", "En az bir geçerli hizmet seçiniz.");
        if (form.Id == 0 && (form.Password == null || form.Password.Length < 6))
            ModelState.AddModelError("Password", "En az 6 karakterli bir şifre giriniz.");
        if (!ModelState.IsValid) return await Form(form);
        await using var transaction = await db.Database.BeginTransactionAsync();
        Doctor doctor;
        if (form.Id == 0)
        {
            var user = new ApplicationUser { UserName = form.Email, Email = form.Email };
            var result = await users.CreateAsync(user, form.Password!);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                return await Form(form);
            }
            var roleResult = await users.AddToRoleAsync(user, "Veteriner");
            if (!roleResult.Succeeded)
            {
                ModelState.AddModelError("", "Veteriner rolü atanamadı.");
                return await Form(form);
            }
            doctor = new Doctor { UserId = user.Id };
            db.Doctors.Add(doctor);
        }
        else
        {
            var item = await db.Doctors.Include(d => d.User).Include(d => d.Services).FirstOrDefaultAsync(d => d.Id == form.Id);
            if (item == null) return NotFound();
            doctor = item;
            if (doctor.User!.Email != form.Email)
            {
                doctor.User.Email = form.Email;
                doctor.User.UserName = form.Email;
                var result = await users.UpdateAsync(doctor.User);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                    return await Form(form);
                }
            }
        }
        doctor.Name = form.Name;
        doctor.Specialty = form.Specialty;
        doctor.StartsAt = form.StartsAt;
        doctor.EndsAt = form.EndsAt;
        doctor.WorksSaturday = form.WorksSaturday;
        doctor.Services = selected;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var d = await db.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == id);
        if (d == null) return NotFound();
        if (await db.Appointments.AnyAsync(a => a.DoctorId == id))
        {
            TempData["Error"] = "Randevusu bulunan hekim silinemez.";
            return RedirectToAction("Index");
        }
        await using var transaction = await db.Database.BeginTransactionAsync();
        db.Doctors.Remove(d);
        await db.SaveChangesAsync();
        var result = await users.DeleteAsync(d.User!);
        if (!result.Succeeded)
        {
            TempData["Error"] = "Hekim hesabı silinemedi.";
            return RedirectToAction("Index");
        }
        await transaction.CommitAsync();
        return RedirectToAction("Index");
    }
}
