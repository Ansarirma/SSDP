using Microsoft.AspNetCore.Mvc;
using SSDP.MessageService.Interfaces;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.MessageService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IConfiguration _configuration;

        public EmailController(IEmailService emailService, ITransactionRepository transactionRepository, IConfiguration configuration)
        {
            _emailService = emailService;
            _transactionRepository = transactionRepository;
            _configuration = configuration;
        }

        [HttpGet("Adhoc-email/{processId}")]
        public async Task<IActionResult> SendAdhocEmail(int processId)
        {
            var transactions = await _transactionRepository.GetTransactionsByProcessIdAsync(processId);
            var transactionList = transactions.ToList();

            if (!transactionList.Any())
            {
                return NotFound($"No transactions found for process ID: {processId}");
            }

            var toEmail = _configuration.GetValue<string>("MessageService:ToEmail") ?? "Mohamed_Ansari@hmsa.com";
            var subject = $"ZapIT Transaction Alert: {transactionList.Count} Records Processed (Process ID: {processId})";
            var templatePath = Path.Combine(AppContext.BaseDirectory, "MailTemplate", "TransactionTemplate.html");
            
            // Fallback for development environment
            if (!System.IO.File.Exists(templatePath))
            {
                templatePath = Path.Combine(Directory.GetCurrentDirectory(), "MailTemplate", "TransactionTemplate.html");
            }

            try
            {
                await _emailService.SendEmailWithRazorTemplateAsync(toEmail, subject, templatePath, transactionList);
                return Ok(new { Message = $"Adhoc email sent successfully to {toEmail} for Process ID {processId}." });
            }
            catch (Exception ex)
            {
                return Problem($"Failed to send email: {ex.Message}");
            }
        }
    }
}
