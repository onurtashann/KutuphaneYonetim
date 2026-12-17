using System.Net;
using System.Net.Mail;

namespace KutuphaneYonetim.Services;

/// <summary>Holds SMTP credentials only in memory for the current app session.</summary>
public static class EmailService
{
    private static string? host;
    private static int port;
    private static string? sender;
    private static string? appPassword;

    public static bool IsConfigured => !string.IsNullOrWhiteSpace(host)
        && !string.IsNullOrWhiteSpace(sender)
        && !string.IsNullOrWhiteSpace(appPassword)
        && port > 0;

    public static void Configure(string smtpHost, int smtpPort, string email, string password)
    {
        host = smtpHost.Trim();
        port = smtpPort;
        sender = email.Trim();
        appPassword = password.Trim().Replace(" ", "");
    }

    public static async Task SendAsync(string recipient, string subject, string body)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Önce giriş ekranındaki E-posta ayar/test düğmesinden SMTP ayarlarını yapın.");
        if (string.IsNullOrWhiteSpace(recipient) || !recipient.Contains('@'))
            throw new ArgumentException("Geçerli bir alıcı e-posta adresi girin.");

        using var client = new SmtpClient(host!, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(sender, appPassword)
        };
        using var message = new MailMessage(sender!, recipient.Trim(), subject, body);
        await client.SendMailAsync(message);
    }
}
