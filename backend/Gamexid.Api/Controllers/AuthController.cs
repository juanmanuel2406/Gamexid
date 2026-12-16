using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using static Gamexid.Api.LoginCodes;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Gamexid.Models;
using Gamexid.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Gamexid.Api.Controllers;

public record LoginRequest([Required, EmailAddress, MaxLength(160)] string Email, [Required, MaxLength(256)] string Password);


[ApiController, Route("api/access")]
public class AuthController(GamexidDbContext db, AccountMail mail, IDataProtectionProvider provider) : ControllerBase
{
    private readonly IDataProtector codes = provider.CreateProtector("Gamexid.codes");
    private readonly ITimeLimitedDataProtector devices = provider.CreateProtector("Gamexid.device").ToTimeLimitedDataProtector();
    private string Ip => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    private const string Device = "gx-device";

    private static bool Valid(User user, string password) =>
        user.PasswordHash.StartsWith("$2")
            ? BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
            : new PasswordHasher<string>().VerifyHashedPassword(user.Email, user.PasswordHash, password) != PasswordVerificationResult.Failed;

    private async Task Save(User? user, string outcome)
    {
        if (user != null) user.Revision = Guid.NewGuid();
        db.LoginEvents.Add(new LoginEvent { UserId = user?.Id, Outcome = outcome, Ip = Ip });
        await db.SaveChangesAsync();
    }

    private async Task<IActionResult> Reject(User? user, string outcome)
    {
        await Save(user, outcome);
        return Unauthorized(new { mensaje = "Acceso denegado. Revisá tus datos o solicitá un nuevo enlace." });
    }

    [AllowAnonymous, HttpPost("login"), EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, ct);
        if (user is not { IsActive: true, Confirmed: true } || user.LockedUntil > DateTime.UtcNow)
            return await Reject(user, "blocked");
        if (!Valid(user, request.Password))
        {
            if (++user.Failures >= 5)
            {
                user.LockedUntil = DateTime.UtcNow.AddMinutes(15);
                user.Failures = 0;
                user.Challenge = null;
            }
            return await Reject(user, "password");
        }
        user.Failures = 0;
        user.Challenge = null;
        if (Known(user, true)) return await Grant(user, true);
        var challenge = Token();
        user.Challenge = Hash(challenge);
        user.Attempts = 0;
        user.CodeExpiry = DateTime.UtcNow.AddMinutes(10);
        var totp = user.ProtectedTotp != null && user.Role == UserRole.Administrator;
        if (!totp)
        {
            var code = RandomNumberGenerator.GetInt32(1000000).ToString("D6");
            user.ProtectedCode = codes.Protect(code);
            await mail.Send(email, "Código de Gamexid", $"Tu código es {code}. Vence en 10 minutos.");
        }
        await Save(user, "challenge");
        return Ok(new { challenge, totp });
    }

    public record Verification([Required, StringLength(64)] string Challenge, [Required, StringLength(6)] string Code, bool Remember);

    [AllowAnonymous, HttpPost("verify"), EnableRateLimiting("login")]
    public async Task<IActionResult> Verify(Verification input)
    {
        var hash = Hash(input.Challenge);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Challenge == hash);
        if (user is not { IsActive: true, Confirmed: true } || user.CodeExpiry == null || user.CodeExpiry <= DateTime.UtcNow ||
            user.LockedUntil > DateTime.UtcNow || user.Attempts >= 5)
            return await Reject(user, "expired");
        var valid = user.Role == UserRole.Administrator && user.ProtectedTotp != null
            ? CheckTotp(user, user.ProtectedTotp, input.Code)
            : user.ProtectedCode != null && codes.Unprotect(user.ProtectedCode) == input.Code;
        if (!valid)
        {
            if (++user.Attempts >= 5)
            {
                user.Challenge = null;
                user.LockedUntil = DateTime.UtcNow.AddMinutes(15);
            }
            return await Reject(user, "code");
        }
        user.Challenge = user.ProtectedCode = null;
        return await Grant(user, input.Remember);
    }

    private bool CheckTotp(User user, string secret, string code)
    {
        var key = codes.Unprotect(Convert.FromBase64String(secret));
        var step = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        if (step <= user.LastStep || Totp(key, step) != code) return false;
        user.LastStep = step;
        return true;
    }

    private bool Known(User user, bool trusted)
    {
        if (!Request.Cookies.TryGetValue(Device, out var cookie)) return false;
        try
        {
            var value = devices.Unprotect(cookie);
            var prefix = $"{user.Id}:{user.SessionVersion}:";
            return value == prefix + "True" || (!trusted && value == prefix + "False");
        }
        catch (Exception e) when (e is CryptographicException or FormatException) { return false; }
    }

    private async Task<IActionResult> Grant(User user, bool remember)
    {
        var trusted = Known(user, true);
        if (user.Role != UserRole.Administrator && (user.BranchId == null ||
            !await db.Branches.AnyAsync(b => b.Id == user.BranchId && b.IsActive)))
            return await Reject(user, "branch");
        if (!Known(user, false))
            await mail.Send(user.Email, "Nuevo dispositivo en Gamexid", $"Acceso el {DateTime.UtcNow:u} desde {Ip}. Si no fuiste vos, restablecé tu contraseña.");
        await Save(user, "success");
        if (!trusted)
        {
            var duration = TimeSpan.FromDays(30);
            var cookie = devices.Protect($"{user.Id}:{user.SessionVersion}:{remember}", duration);
            Response.Cookies.Append(Device, cookie, new CookieOptions
            {
                HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, MaxAge = duration, Path = "/"
            });
        }
        var principal = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim("version", user.SessionVersion.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        ], CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return Ok(Profile(user));
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var user = await User.ActiveUserAsync(db, ct);
        return user is null ? Unauthorized() : Ok(Profile(user));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    private static object Profile(User user) => new { user.Id, user.FullName, user.Email, user.Role, user.BranchId, user.IsActive };

    public record Address([EmailAddress, Required, MaxLength(160)] string Email);
    public record Reset([Required, MaxLength(64)] string Token, [Required, MinLength(12), MaxLength(72)] string Password);
    public record Change([Required, MaxLength(256)] string Current, [Required, MinLength(12), MaxLength(72)] string Password);
    public record Account([Required, MaxLength(120)] string FullName, [Required, EmailAddress, MaxLength(160)] string Email,
        UserRole Role, int? BranchId, bool IsActive);

    [AllowAnonymous, HttpPost("recover"), EnableRateLimiting("login")]
    public async Task<IActionResult> Recover(Address request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(x => x.Email == email && x.IsActive);
        if (user != null) await SendLink(user);
        return Accepted();
    }

    private async Task SendLink(User user)
    {
        var token = Token();
        user.LinkHash = Hash(token);
        user.LinkExpiry = DateTime.UtcNow.AddDays(1);
        user.Revision = Guid.NewGuid();
        await mail.Link(user.Email, token, !user.Confirmed);
        await db.SaveChangesAsync();
    }

    [AllowAnonymous, HttpPost("reset"), EnableRateLimiting("login")]
    public async Task<IActionResult> ResetPassword(Reset input)
    {
        var hash = Hash(input.Token);
        var user = await db.Users.SingleOrDefaultAsync(u => u.LinkHash == hash && u.IsActive);
        if (user == null || user.LinkExpiry == null || user.LinkExpiry <= DateTime.UtcNow) return BadRequest();
        return await SetPassword(user, input.Password);
    }

    [HttpPost("password"), EnableRateLimiting("login")]
    public async Task<IActionResult> Password(Change input)
    {
        var user = await User.ActiveUserAsync(db, default);
        if (user == null || !Valid(user, input.Current)) return Forbid();
        return await SetPassword(user, input.Password);
    }

    private static void Revoke(User user)
    {
        user.LinkHash = user.Challenge = user.ProtectedCode = null;
        user.SessionVersion = user.Revision = Guid.NewGuid();
    }

    private async Task<IActionResult> SetPassword(User user, string password)
    {
        if (System.Text.Encoding.UTF8.GetByteCount(password) > 72) return BadRequest();
        db.Attach(user);
        Revoke(user);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, 12);
        user.Confirmed = true;
        user.LockedUntil = null;
        user.Failures = 0;
        await db.SaveChangesAsync();
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    [Authorize(Roles = "Administrator"), HttpGet("users")]
    public async Task<IActionResult> Users() =>
        Ok((await db.Users.AsNoTracking().OrderBy(u => u.FullName).ToListAsync()).Select(Profile));

    [Authorize(Roles = "Administrator"), HttpPost("users/{id:int?}")]
    public async Task<IActionResult> Edit(Account input, int? id = null)
    {
        if (input.Role is not (UserRole.Administrator or UserRole.Operator)) return BadRequest();
        if (input.Role == UserRole.Operator && !await db.Branches.AnyAsync(b => b.Id == input.BranchId && b.IsActive))
            return BadRequest(new { mensaje = "Seleccioná una sucursal activa." });
        var email = input.Email.ToLowerInvariant().Trim();
        if (await db.Users.AnyAsync(u => u.Email == email && u.Id != id)) return Conflict();
        var user = id == null ? new User { Email = email, FullName = input.FullName, PasswordHash = "" }
            : await db.Users.FindAsync(id);
        if (user == null) return NotFound();
        if (id?.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier) || email != user.Email) return Forbid();
        if (id == null) db.Users.Add(user);
        Revoke(user);
        user.FullName = input.FullName.Trim();
        user.IsActive = input.IsActive;
        user.Role = input.Role;
        user.BranchId = input.Role == UserRole.Operator ? input.BranchId : null;
        if (user.Role != UserRole.Administrator) user.ProtectedTotp = null;
        if (user.IsActive && !user.Confirmed) await SendLink(user);
        else await db.SaveChangesAsync();
        return Ok(Profile(user));
    }

    public record Enrollment([MaxLength(1024)] string? Challenge, [MaxLength(6)] string Code = "");

    [Authorize(Roles = "Administrator"), HttpPost("totp"), EnableRateLimiting("login")]
    public async Task<IActionResult> Enroll(Enrollment input)
    {
        var user = await User.ActiveUserAsync(db, default);
        if (user == null || user.ProtectedTotp != null) return Forbid();
        var setup = provider.CreateProtector($"setup:{user.Id}:{user.SessionVersion}").ToTimeLimitedDataProtector();
        if (input.Challenge == null)
        {
            var key = RandomNumberGenerator.GetBytes(20);
            var secret = Convert.ToBase64String(codes.Protect(key));
            return Ok(new { key = Base32(key), challenge = setup.Protect(secret, TimeSpan.FromMinutes(10)) });
        }
        string value;
        try { value = setup.Unprotect(input.Challenge); }
        catch (Exception e) when (e is CryptographicException or FormatException) { return BadRequest(); }
        if (!CheckTotp(user, value, input.Code)) return BadRequest();
        db.Attach(user);
        user.ProtectedTotp = value;
        Revoke(user);
        await db.SaveChangesAsync();
        await HttpContext.SignOutAsync();
        return NoContent();
    }
}
