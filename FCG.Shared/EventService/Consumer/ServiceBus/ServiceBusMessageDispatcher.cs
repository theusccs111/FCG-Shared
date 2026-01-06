using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;

namespace FCG.Shared.EventService.Consumer.ServiceBus
{
    public class ServiceBusMessageDispatcher
    {
        private readonly IDictionary<string, IMessageHandler> _handlers;
        private readonly ILogger<ServiceBusMessageDispatcher> _logger;

        public ServiceBusMessageDispatcher(
            IEnumerable<IMessageHandler> handlers,
            ILogger<ServiceBusMessageDispatcher> logger)
        {
            _logger = logger;
            _handlers = handlers.ToDictionary(h => h.MessageType, h => h, StringComparer.OrdinalIgnoreCase);
        }

        public async Task DispatchAsync(ProcessMessageEventArgs args)
        {
            var message = args.Message;

            var messageType = args.Message.Subject;

            if (messageType == null || !_handlers.TryGetValue(messageType, out var handler))
            {
                _logger.LogWarning("Nenhum handler registrado para MessageType {MessageType}", messageType);
                await args.DeadLetterMessageAsync(message, "UnknownMessageType", $"Tipo {messageType} não suportado");
                return;
            }

            _logger.LogInformation("Despachando mensagem do tipo {MessageType}", messageType);

            await handler.HandleAsync(message.Body.ToString(), args.CancellationToken);

            await args.CompleteMessageAsync(message);
        }
    }
}
