using FCG.Shared.EventService.Enums;

namespace FCG.Shared.EventService.Contracts.Library
{
    public record LibraryOrderEvent(Guid ItemId, Guid UserId, Guid GameId, EOrderStatus Status, decimal? PricePaid, EPaymentType PaymentType);
    public record LibraryItemCreatedEvent(Guid ItemId, Guid UserId, Guid GameId, EOrderStatus Status, decimal? PricePaid, EPaymentType PaymentType);
    public record LibraryGameDeletedEvent(Guid GameId);
    public record LibraryUserDeletedEvent(Guid UserId);
    public record LibraryPaymentFailedEvent(Guid OrderId);
    public record LibraryPaymentAprovedEvent(Guid OrderId);
}
