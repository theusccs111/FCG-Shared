using FCG.Shared.EventService.Enums;

namespace FCG.Shared.EventService.Contracts.Payment
{
    public record PaymentProcessedEvent(Guid PaymentId, Guid OrderId, EPaymentType PaymentType, EPaymentStatus PaymentStatus);
}
