namespace FCG.Shared.EventService.Consumer
{
    public interface IMessageHandler
    {
        string MessageType { get; }

        Task HandleAsync(string message, CancellationToken cancellationToken);
    }
}
