namespace FCG.Shared.EventService.Publisher
{
    public interface IEventServicePublisher
    {
        Task PublishAsync<T>(T evt, string queueName, string subject);
    }
}
