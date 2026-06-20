using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Threading.Channels;
using SSDP.Database.Models;
using SSDP.MessageService.Interfaces;

namespace SSDP.MessageService.Services
{
    public class RabbitMQProducer : IMessageProducer
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RabbitMQProducer> _logger;
        private IConnection? _connection;
        private IChannel? _channel;
        public RabbitMQProducer(IConfiguration configuration, IServiceProvider serviceProvider, ILogger<RabbitMQProducer> logger)
        {
            _configuration = configuration;
            _serviceProvider = serviceProvider;
            _logger = logger;

        }

        public async Task SendMessageAsync<T>(T message, CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
                UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
                Password = _configuration["RabbitMQ:Password"] ?? "guest"
            };

            try
            {
                _connection = await factory.CreateConnectionAsync(stoppingToken);
                _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

                await _channel.QueueDeclareAsync(queue: "messages", durable: false, exclusive: false, autoDelete: false, arguments: null, cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(_channel);
                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    _logger.LogInformation("Message received from RabbitMQ.");

                    try
                    {
                        var payload = JsonConvert.DeserializeObject<EmailMessagePayload>(message);
                        if (payload != null)
                        {
                            using (var scope = _serviceProvider.CreateScope())
                            {
                                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                                 var transactions = payload.Data;

                                 string subject = $"ZapIT Transaction Alert: {transactions.Count} Records Processed";
                                 
                                 string templatePath = Path.Combine(AppContext.BaseDirectory, "MailTemplate", "TransactionTemplate.html");
                                 // Fallback if not in base directory (e.g. during development)
                                 if (!File.Exists(templatePath))
                                 {
                                     templatePath = Path.Combine("MailTemplate", "TransactionTemplate.html");
                                 }

                                 await emailService.SendEmailWithRazorTemplateAsync(payload.To, subject, templatePath, transactions, payload.From);
                             }
                         }
                     }
                     catch (Exception ex)
                     {
                         _logger.LogError(ex, "Error processing RabbitMQ message.");
                     }

                     await _channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                 };

                 await _channel.BasicConsumeAsync(queue: "messages", autoAck: false, consumer: consumer, cancellationToken: stoppingToken);

                 // Keep the service alive
                 while (!stoppingToken.IsCancellationRequested)
                 {
                     await Task.Delay(1000, stoppingToken);
                 }
             }
             catch (Exception ex)
             {
                 if (!stoppingToken.IsCancellationRequested)
                 {
                     _logger.LogCritical(ex, "Fatal error in RabbitMQ consumer.");
                 }
             }
             finally
             {
                 if (_channel != null) await _channel.CloseAsync(cancellationToken: stoppingToken);
                 if (_connection != null) await _connection.CloseAsync(cancellationToken: stoppingToken);
             }

             _logger.LogInformation("Process Service Backgound is stopping.");
         }
         private class EmailMessagePayload
         {
             public string From { get; set; } = string.Empty;
             public string To { get; set; } = string.Empty;
             public List<CategorySubmissionRequestTransaction> Data { get; set; } = new();
         }
     }
 }

