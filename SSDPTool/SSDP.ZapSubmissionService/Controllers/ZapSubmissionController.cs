using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSDP.Database.Models;
using SSDP.Database.Repositories;
using SSDP.Database.Interfaces;

namespace SSDP.ZapSubmissionService.Controllers;

[Authorize]
[ApiController]
[Route("api/submitzap")]
public class ZapSubmissionController : ControllerBase
{
    private readonly IProcessRepository _processRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILogger<ZapSubmissionController> _logger;

    public ZapSubmissionController(
        IProcessRepository processRepository,
        ITransactionRepository transactionRepository,
        ILogger<ZapSubmissionController> logger)
    {
        _processRepository = processRepository;
        _transactionRepository = transactionRepository;
        _logger = logger;
    }

    [HttpPost("process")]
    public async Task<IActionResult> SubmitProcess([FromBody] CategorySubmissionRequest process)
    {
        try
        {
            var UserID = User.FindFirst("UserID")!.Value;
            var id = await _processRepository.InsertProcessDetailsAsync(process);
            return Ok(new { Id = id, Message = "Process submitted successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting process.");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }

    [HttpPost("transaction")]
    public async Task<IActionResult> SubmitTransaction([FromBody] CategorySubmissionRequestTransaction transaction)
    {
        try
        {
            transaction.StatusId = 1;
            var id = await _transactionRepository.InsertTransactionDetailAsync(transaction);
            return Ok(new { Id = id, Message = "Transaction submitted successfully and is pending dispatch." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting transaction.");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }
}
