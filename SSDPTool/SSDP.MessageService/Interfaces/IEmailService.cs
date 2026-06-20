namespace SSDP.MessageService.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body, string? fromEmail = null);
    Task SendEmailWithTemplateAsync(string toEmail, string subject, string templatePath, Dictionary<string, string> placeholders, string? fromEmail = null);
    Task SendEmailWithRazorTemplateAsync<T>(string toEmail, string subject, string templatePath, T model, string? fromEmail = null);
}
