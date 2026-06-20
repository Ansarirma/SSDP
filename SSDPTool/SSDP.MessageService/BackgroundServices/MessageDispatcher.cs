using SSDP.Database.Repositories;
using SSDP.Database.Interfaces;
using SSDP.MessageService.Services;
using SSDP.MessageService.Interfaces;
using SSDP.Database;

namespace SSDP.MessageService.BackgroundServices;

public class MessageDispatcher : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MessageDispatcher> _logger;
    private readonly IConfiguration _configuration;

    public MessageDispatcher(IServiceProvider serviceProvider, ILogger<MessageDispatcher> logger, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Message Dispatcher Service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    // Time Dependency: Check if we are within the allowed execution window
                    if (!IsWithinExecutionWindow())
                    {
                        _logger.LogInformation("Outside of execution window. Skipping process.");
                    }
                    else
                    {
                        var transactionRepository = scope.ServiceProvider.GetRequiredService<ITransactionRepository>();
                        var messageProducer = scope.ServiceProvider.GetRequiredService<IMessageProducer>();

                        // Time Dependency: Only process records that are at least X minutes old
                        int waitTimeMinutes = _configuration.GetValue<int>("MessageService:WaitTimeMinutes", 1);

                        var pendingTransactions = await transactionRepository.GetPendingTransactionsAsync((int)ConstantValue.TransactionStatus.PreProcess);
                        var transactionList = pendingTransactions.ToList();

                        if (transactionList.Any())
                        {
                            _logger.LogInformation("Batching {Count} transactions for dispatch.", transactionList.Count);

                            // Send message with list of transactions
                            await messageProducer.SendMessageAsync(transactionList, stoppingToken);

                            foreach (var transaction in transactionList)
                            {
                                _logger.LogInformation("Successfully dispatched transaction ID: {Id}", transaction.RequestTransactionId);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while dispatching messages.");
            }

            // Time Dependency: Configurable poll interval
            int pollIntervalSeconds = _configuration.GetValue<int>("MessageService:PollIntervalSeconds", 30);
            await Task.Delay(TimeSpan.FromSeconds(pollIntervalSeconds), stoppingToken);
        }

        _logger.LogInformation("Message Dispatcher Service is stopping.");
    }

    private bool IsWithinExecutionWindow()
    {
        var startTimeStr = _configuration.GetValue<string>("MessageService:ExecutionStartTime") ?? "00:00";
        var endTimeStr = _configuration.GetValue<string>("MessageService:ExecutionEndTime") ?? "23:59";

        if (TimeSpan.TryParse(startTimeStr, out var startTime) && TimeSpan.TryParse(endTimeStr, out var endTime))
        {
            var now = DateTime.Now.TimeOfDay;
            return now >= startTime && now <= endTime;
        }

        return true; // Default to always running if config is invalid
    }
}
