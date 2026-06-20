namespace SSDP.MessageService.Interfaces;

public interface IMessageProducer
{
    Task SendMessageAsync<T>(T message, CancellationToken stoppingToken);
}
