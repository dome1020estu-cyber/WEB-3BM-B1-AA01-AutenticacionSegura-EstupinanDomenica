namespace AutenticacionSeguraWeb_AA01.Services;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody);
}