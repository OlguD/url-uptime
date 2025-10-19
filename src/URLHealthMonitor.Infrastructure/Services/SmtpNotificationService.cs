using MailKit.Net.Smtp;
using MimeKit;
using URLHealthMonitor.Application.Interfaces;

namespace URLHealthMonitor.Infrastructure.Services;

public class SmtpNotificationService : INotificationService
{
    private readonly string _smtpHost = "smtp.example.com";
    private readonly int _smtpPort = 587;
    private readonly string _smtpUser = "user@example.com";
    private readonly string _smtpPass = "password";

    public async Task NotifyAsync(string email, string message)
    {
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress("URL Monitor", _smtpUser));
        msg.To.Add(MailboxAddress.Parse(email));
        msg.Subject = "URL Down Alert!";
        msg.Body = new TextPart("plain") { Text = message };

        using var client = new SmtpClient();
        await client.ConnectAsync(_smtpHost, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_smtpUser, _smtpPass);
        await client.SendAsync(msg);
        await client.DisconnectAsync(true);
    }
}