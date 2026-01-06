namespace FCG.Shared.EventService.Consumer
{
    public interface IQueueConsumer
    {
        Task ProcessQueueMessages(string queueName, CancellationToken stoppingToken);
    }
}
