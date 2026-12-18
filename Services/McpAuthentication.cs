using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class McpAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder,
    UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header) || header.Scheme != "Basic" || header.Parameter == null)
            return AuthenticateResult.NoResult();
        try
        {
            var parts = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter)).Split(':', 2);
            if (parts.Length != 2) return AuthenticateResult.Fail("Geçersiz kimlik bilgisi.");
            var user = await users.FindByEmailAsync(parts[0]);
            if (user == null || !(await signIn.CheckPasswordSignInAsync(user, parts[1], true)).Succeeded)
                return AuthenticateResult.Fail("Giriş başarısız.");
            var principal = await signIn.CreateUserPrincipalAsync(user);
            return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
        }
        catch (FormatException)
        {
            return AuthenticateResult.Fail("Geçersiz kimlik bilgisi.");
        }
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = 401;
        Response.Headers.WWWAuthenticate = "Basic realm=\"VeterinerKlinigi\"";
        return Task.CompletedTask;
    }
}
