namespace FCG.Shared.EventService.Contracts.Game
{
    public record GameCreatedEvent(Guid GameId, string Title, decimal Price, int LaunchYear, string Developer, string Genre);
    public record GameUpdatedEvent(Guid GameId, string Title, decimal Price, int LaunchYear, string Developer, string Genre);
    public record GameDeletedEvent(Guid GameId);
    public record GameSoldEvent(Guid GameId);
}
