using System.Net;
using System.Net.Mail;

namespace Gamexid.Api;

public class AccountMail(IConfiguration config)
{
    public virtual async Task Send(string email, string subject, string message)
    {
        using var smtp = new SmtpClient(config["Mail:Host"], config.GetValue("Mail:Port", 587))
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(config["Mail:User"], config["Mail:Password"])
        };
        using var mail = new MailMessage(config["Mail:From"]!, email, subject, message);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await smtp.SendMailAsync(mail, timeout.Token);
    }

    public Task Link(string email, string token, bool invite)
    {
        var site = new Uri(config["Mail:PublicUrl"]!);
        if (site.Scheme != "https" && !site.IsLoopback) throw new InvalidOperationException();
        var title = invite ? "Confirmá tu cuenta" : "Restablecé tu contraseña";
        return Send(email, $"Gamexid · {title}", $"{title} antes de 24 horas en {site.GetLeftPart(UriPartial.Authority)}/login#token={token}");
    }
}
