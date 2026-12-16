using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using Gamexid.Api;
using Gamexid.Api.Controllers;
using Gamexid.Models;
using Gamexid.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Gamexid.Tests;

public class StockAndLoginTests
{
    [Fact]
    public void TransferRequiresReceiptBeforeSale()
    {
        var unit = new SerializedUnit { SerialNumber = "GX", CurrentBranchId = 1 };
        InventoryMovement? Move(int branch, string action, int? to = null, string? reason = null) =>
            StockService.Move(unit, new(branch, "GX", action, to, reason), 1);

        Assert.Null(Move(2, "sale"));
        Assert.Null(Move(1, "send", 1));
        Assert.Equal(MovementType.Transfer, Move(1, "send", 2)!.Type);
        Assert.Null(Move(1, "sale"));
        Assert.Null(Move(1, "receive"));
        Assert.NotNull(Move(2, "receive"));
        Assert.Equal(2, unit.CurrentBranchId);
        Assert.Null(Move(2, "receive"));
        Assert.NotNull(Move(2, "sale"));
        Assert.Null(Move(2, "sale"));
        Assert.NotNull(Move(2, "return"));
        Assert.Null(Move(2, "adjust"));
        Assert.NotNull(Move(2, "adjust", null, "Rotura"));
        Assert.Null(Move(2, "sale"));
        Assert.NotNull(Move(2, "restore", null, "Corrección"));
        Assert.NotNull(Move(2, "supplier"));
        Assert.Null(Move(2, "sale"));
    }

    [Fact]
    public void AuthenticatorMatchesStandardVector()
    {
        var key = Encoding.ASCII.GetBytes("12345678901234567890");
        Assert.Equal("287082", LoginCodes.Totp(key, 1));
        Assert.Equal("GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ", LoginCodes.Base32(key));
    }

    private sealed class Mail() : AccountMail(null!)
    {
        public string? Code;
        public override Task Send(string email, string subject, string message)
        {
            Code = message.Split(' ')[3].TrimEnd('.');
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task ConfirmationAndCodeWorkOnlyOnce()
    {
        await using var db = new GamexidDbContext(new DbContextOptionsBuilder<GamexidDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        await using var container = services.BuildServiceProvider();
        var mail = new Mail();
        var auth = new AuthController(db, mail, container.GetRequiredService<IDataProtectionProvider>())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { RequestServices = container } }
        };
        var token = LoginCodes.Token();
        var user = new User
        {
            FullName = "Test", Email = "test@example.invalid", PasswordHash = "",
            Role = UserRole.Administrator, LinkHash = LoginCodes.Hash(token), LinkExpiry = DateTime.UtcNow.AddHours(1)
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var reset = new AuthController.Reset(token, "temporary-demo-password");
        Assert.IsType<NoContentResult>(await auth.ResetPassword(reset));
        Assert.True(user.Confirmed);
        Assert.IsType<BadRequestResult>(await auth.ResetPassword(reset));
        var login = Assert.IsType<OkObjectResult>(await auth.Login(new(user.Email, reset.Password), default));
        var challenge = (string)login.Value!.GetType().GetProperty("challenge")!.GetValue(login.Value)!;
        var verification = new AuthController.Verification(challenge, mail.Code!, true);
        Assert.IsType<OkObjectResult>(await auth.Verify(verification));
        Assert.Contains(auth.Response.Headers.SetCookie, header => header!.StartsWith("gx-device="));
        Assert.IsType<UnauthorizedObjectResult>(await auth.Verify(verification));
    }

    [Fact]
    public async Task PasswordDoesNotGrantAccessAndFiveBadCodesLockTheAccount()
    {
        await using var db = new GamexidDbContext(new DbContextOptionsBuilder<GamexidDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var mail = new Mail();
        var auth = new AuthController(db, mail, new EphemeralDataProtectionProvider())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        var login = new LoginRequest("qa@example.invalid", "example12345");
        var user = new User { FullName = "QA", Email = login.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(login.Password, 4) };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        Assert.IsType<UnauthorizedObjectResult>(await auth.Login(login, default));
        Assert.Null(mail.Code);
        user.Confirmed = true;
        var result = Assert.IsType<OkObjectResult>(await auth.Login(login, default));
        var challenge = (string)result.Value!.GetType().GetProperty("challenge")!.GetValue(result.Value)!;
        Assert.Equal(6, mail.Code!.Length);
        Assert.False(auth.User.Identity!.IsAuthenticated);
        for (int i = 0; i < 5; i++)
            Assert.IsType<UnauthorizedObjectResult>(await auth.Verify(new(challenge, "xxxxxx", false)));
        Assert.Null(user.Challenge);
        Assert.True(user.LockedUntil > DateTime.UtcNow);
        Assert.IsType<UnauthorizedObjectResult>(await auth.Verify(new(challenge, mail.Code, false)));
    }
}
