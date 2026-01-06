using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace FCG.Shared.EventService.Publisher.ServiceBus
{
    public class ServiceBusEventPublisher(ServiceBusClient client) : IEventServicePublisher
    {
        public async Task PublishAsync<T>(T evt, string queueName, string subject)
        {
            var sender = client.CreateSender(queueName);
            var body = JsonSerializer.Serialize(evt);
            var message = new ServiceBusMessage(body)
            {
                ContentType = "application/json",
                Subject = subject
            };
            await sender.SendMessageAsync(message);
        }
    }
}
