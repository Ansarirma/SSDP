using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using SSDP.Database;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;
namespace SSDP.ZapSubmissionService.BackgroundServices;

public class ProcessServiceBackgound : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ProcessServiceBackgound> _logger;
    private readonly IConfiguration _configuration;

    public ProcessServiceBackgound(IServiceProvider serviceProvider, ILogger<ProcessServiceBackgound> logger, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Process Service Backgound for submitted request is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    
                    var transactionRepository = scope.ServiceProvider.GetRequiredService<ITransactionRepository>();
                    var transaction = await transactionRepository.GetSubmittedTrascationdetailsAsync();
                    if (transaction != null)
                    {

                        foreach (CategorySubmissionRequestTransaction transactionDetail in transaction)
                        {
                            await UpdateStatusAsync(transactionDetail);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "RabbitMQ connection error or broker unreachable. Retrying in 5 seconds...");
                await Task.Delay(5000, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Process Service Background is shutting down.");
            }
            int pollIntervalSeconds = _configuration.GetValue<int>("ProcessService:PollIntervalSeconds", 30);
            await Task.Delay(TimeSpan.FromSeconds(pollIntervalSeconds), stoppingToken);

        }
    }

    private async Task UpdateStatusAsync(CategorySubmissionRequestTransaction transactionData)
    {
        using var scope = _serviceProvider.CreateScope();
        var transaction = scope.ServiceProvider.GetRequiredService<ITransactionRepository>();
        var stat = scope.ServiceProvider.GetRequiredService<IStatusRepository>();
        var dynamicRepos = scope.ServiceProvider.GetRequiredService<IDynamicDbRepository>();

        _logger.LogInformation("Updated RequestID {RequestId}, Transaction ID {RequestTransactionId} to Status {Status}", transactionData.RequestId, transactionData.RequestTransactionId, transactionData.Status);

        // 1. Update the Process Status based on the transaction
        var step = await stat.GetZapIT_StatusStep((int)ConstantValue.TransactionStatus.PreProcess);
        if (step != null)
        {
            await transaction.UpdateTransactionStatusAsync(transactionData.RequestTransactionId, (int)ConstantValue.TransactionStatus.PreProcess);
            string dynamicConnectionString = string.Format(_configuration.GetConnectionString(ConstantValue.ConnectionStrings.DynamicConnectionString)!, step.ServerName, step.DatabaseName);
            var param = new Dictionary<string, object> { { "@TransactionID", transactionData.RequestTransactionId } };
            await dynamicRepos.ExecuteNonQueryAsync(dynamicConnectionString, step.StoreProcedureName, param);
        }
    }

    private class EmailMessagePayload
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public CategorySubmissionRequestTransaction Data { get; set; } = null!;
    }
}
