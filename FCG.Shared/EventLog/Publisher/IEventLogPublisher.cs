using FCG.Shared.EventLog.Contracts;

namespace FCG.Shared.EventLog.Publisher
{
    public interface IEventLogPublisher
    {
        Task PublishAsync(IEventLogMessage evt);
    }
}
