using System.Net;
using System.Net.Mail;
using AutenticacionSeguraWeb_AA01.Services;

namespace AutenticacionSeguraWeb_AA01.Infrastructure;

public class SmtpEmailService(IConfiguration configuration) : IEmailService
{
    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        var section = configuration.GetSection("EmailSettings");
        var host = section["Host"] ?? throw new InvalidOperationException("Falta EmailSettings:Host");
        var port = int.Parse(section["Port"] ?? "587");
        var username = section["Username"] ?? throw new InvalidOperationException("Falta EmailSettings:Username");
        var password = section["Password"] ?? throw new InvalidOperationException("Falta EmailSettings:Password");
        var fromEmail = section["FromEmail"] ?? username;
        var displayName = section["DisplayName"] ?? "Mantenimiento Automotriz";

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(username, password)
        };

        using var message = new MailMessage
        {
            From = new MailAddress(fromEmail, displayName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        message.To.Add(toEmail);
        await client.SendMailAsync(message);
    }
}