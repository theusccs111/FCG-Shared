using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;

namespace FCG.Shared.EventService.Consumer.ServiceBus
{
    public class QueueConsumer(ServiceBusClient serviceBusClient, ILogger<QueueConsumer> logger, ServiceBusMessageDispatcher dispatcher) : IQueueConsumer
    {
        public async Task ProcessQueueMessages(string queueName, CancellationToken stoppingToken)
        {
            await using ServiceBusProcessor processor = serviceBusClient.CreateProcessor(queueName);

            processor.ProcessMessageAsync += MessageHandler;
            processor.ProcessErrorAsync += ErrorHandler;

            await processor.StartProcessingAsync(stoppingToken);
            logger.LogInformation("Consumer running at: {time} on queue: {queue}", DateTimeOffset.Now, queueName);
            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception) { throw; }
        }

        private async Task MessageHandler(ProcessMessageEventArgs args)
        {
            logger.LogInformation("Mensagem recebida");
            await dispatcher.DispatchAsync(args);
        }

        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            logger.LogError(args.ErrorSource.ToString());
            logger.LogError(args.FullyQualifiedNamespace);
            logger.LogError(args.EntityPath);
            logger.LogError(args.Exception.ToString());
            return Task.CompletedTask;
        }
    }
}
