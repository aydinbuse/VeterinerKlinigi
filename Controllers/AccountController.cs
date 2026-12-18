using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

public class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : Controller
{
    public IActionResult Login() => View(new AccountForm());
    [HttpPost]
    public async Task<IActionResult> Login(AccountForm form)
    {
        if (ModelState.IsValid)
        {
            var result = await signIn.PasswordSignInAsync(form.Email, form.Password, false, true);
            if (result.Succeeded) return RedirectToAction("Index", "Home");
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
        }
        return View(form);
    }

    public IActionResult Register() => View(new AccountForm());
    [HttpPost]
    public async Task<IActionResult> Register(AccountForm form)
    {
        if (form.Password.Length < 6) ModelState.AddModelError("Password", "Şifre en az 6 karakter olmalıdır.");
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser { Email = form.Email, UserName = form.Email };
            var result = await users.CreateAsync(user, form.Password);
            if (result.Succeeded)
            {
                await users.AddToRoleAsync(user, "Uye");
                await signIn.SignInAsync(user, false);
                return RedirectToAction("Index", "Home");
            }
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        }
        return View(form);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();
}
