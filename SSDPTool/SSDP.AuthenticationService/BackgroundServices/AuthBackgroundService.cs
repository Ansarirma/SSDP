
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.AuthenticationService.BackgroundServices
{
    public class AuthBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AuthBackgroundService> _logger;
        private readonly IConfiguration _configuration;
        public AuthBackgroundService(IServiceProvider serviceProvider, ILogger<AuthBackgroundService> logger, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AuthBackground Service is starting.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        if (!IsWithinExecutionWindow())
                        {
                            _logger.LogInformation("Outside of execution window. Skipping process.");
                        }
                        else
                        {
                            var TokenRespository = scope.ServiceProvider.GetRequiredService<ITokenRepository>();
                            var tokens = await TokenRespository.GetAllEpiredToken();
                            if (tokens.Any())
                            {

                                await TokenRespository.DeleteToken(tokens);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while running AuthBackground servicec.");
                }
                int pollIntervalSeconds = _configuration.GetValue<int>("AuthService:PollIntervalSeconds", 1);
                await Task.Delay(TimeSpan.FromHours(pollIntervalSeconds), stoppingToken);
            }
            _logger.LogInformation("AuthBackground Service is Stopped.");
        }
        private bool IsWithinExecutionWindow()
        {
            var startTimeStr = _configuration.GetValue<string>("AuthService:ExecutionStartTime") ?? "00:00";
            var endTimeStr = _configuration.GetValue<string>("AuthService:ExecutionEndTime") ?? "23:59";

            if (TimeSpan.TryParse(startTimeStr, out var startTime) && TimeSpan.TryParse(endTimeStr, out var endTime))
            {
                var now = DateTime.Now.TimeOfDay;
                return now >= startTime && now <= endTime;
            }

            return true; // Default to always running if config is invalid
        }
    }
}
