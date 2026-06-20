using System.Net;
using System.Net.Mail;

using SSDP.MessageService.Interfaces;
using RazorEngineCore;

namespace SSDP.MessageService.Services
{

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, string? fromEmail = null)
        {
            try
            {
                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var host = smtpSettings["Server"];
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var enableSsl = bool.Parse(smtpSettings["EnableSsl"] ?? "false");
                var defaultFrom = smtpSettings["SenderEmail"];
                var defaultName = smtpSettings["SenderName"];

                var from = string.IsNullOrEmpty(fromEmail) ? (defaultFrom ?? "noreply@SSDP.com") : fromEmail;

                using var client = new SmtpClient(host);
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(from, defaultName ?? "ZapIT Tool"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                _logger.LogInformation("Sending email to {To} from {From} with subject {Subject}", toEmail, from, subject);
                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", toEmail);
                throw;
            }
        }

        public async Task SendEmailWithTemplateAsync(string toEmail, string subject, string templatePath, Dictionary<string, string> placeholders, string? fromEmail = null)
        {
            try
            {
                if (!File.Exists(templatePath))
                {
                    _logger.LogError("Template file not found: {Path}", templatePath);
                    throw new FileNotFoundException("Email template file not found.", templatePath);
                }

                string body = await File.ReadAllTextAsync(templatePath);

                foreach (var placeholder in placeholders)
                {
                    body = body.Replace($"{{{{{placeholder.Key}}}}}", placeholder.Value);
                }

                await SendEmailAsync(toEmail, subject, body, fromEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send templated email to {To}", toEmail);
                throw;
            }
        }

        public async Task SendEmailWithRazorTemplateAsync<T>(string toEmail, string subject, string templatePath, T model, string? fromEmail = null)
        {
            try
            {
                if (!File.Exists(templatePath))
                {
                    _logger.LogError("Razor template file not found: {Path}", templatePath);
                    throw new FileNotFoundException("Email template file not found.", templatePath);
                }

                string templateSource = await File.ReadAllTextAsync(templatePath);
                
                IRazorEngine razorEngine = new RazorEngine();
                IRazorEngineCompiledTemplate<RazorEngineTemplateBase<T>> compiledTemplate = await razorEngine.CompileAsync<RazorEngineTemplateBase<T>>(templateSource, builder =>
                {
                    builder.AddAssemblyReference(typeof(T).Assembly);
                    builder.AddAssemblyReferenceByName("System.Collections");
                    builder.AddAssemblyReferenceByName("System.Linq");
                });
                string body = await compiledTemplate.RunAsync(instance => 
                {
                    instance.Model = model;
                });

                await SendEmailAsync(toEmail, subject, body, fromEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send Razor templated email to {To}", toEmail);
                throw;
            }
        }
    }
}
