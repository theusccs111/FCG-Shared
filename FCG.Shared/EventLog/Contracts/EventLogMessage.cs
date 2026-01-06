namespace FCG.Shared.EventLog.Contracts
{
    public abstract class EventLogMessage : IEventLogMessage
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Guid EventId { get; set; } = Guid.NewGuid();
    }
}
