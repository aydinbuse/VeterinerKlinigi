using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider provider)
    {
        var db = provider.GetRequiredService<ClinicContext>();
        await db.Database.MigrateAsync();
        var roles = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Admin", "Veteriner", "Uye" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        const string email = "B251200350@sakarya.edu.tr";
        if (await users.FindByEmailAsync(email) == null)
        {
            var admin = new ApplicationUser { Email = email, UserName = email };
            var result = await users.CreateAsync(admin, "sau");
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            await users.AddToRoleAsync(admin, "Admin");
        }
        if (!await db.Clinics.AnyAsync())
        {
            db.Clinics.Add(new Clinic { Name = "Veteriner Kliniği", OpensAt = new TimeOnly(9, 0), ClosesAt = new TimeOnly(18, 0), SaturdayOpen = true });
            db.Services.AddRange(new Service { Name = "Muayene", DurationMinutes = 30, Price = 500 }, new Service { Name = "Aşı", DurationMinutes = 15, Price = 400 }, new Service { Name = "Diş temizliği", DurationMinutes = 60, Price = 900 });
            await db.SaveChangesAsync();
        }
    }
}
