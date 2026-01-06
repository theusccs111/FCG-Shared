namespace FCG.Shared.EventLog.Contracts
{
    public interface IEventLogMessage
    {
        DateTime CreatedAt { get; set; }
        Guid EventId { get; set; }
    }
}
