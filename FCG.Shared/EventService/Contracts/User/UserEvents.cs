namespace FCG.Shared.EventService.Contracts.User
{
    public record UserCreatedEvent(Guid UserId, string Name, string Email, string PasswordHash, string Profile, bool Active);
    public record UserCreatedEmailEvent(Guid UserId, string Name, string Email);
    public record UserDeletedEvent(Guid UserId);
}
