namespace FestivalTickets.Domain.Pricing;

public sealed record BookingPriceResult(
    decimal TicketSubtotal,
    decimal ExtraItemsSubtotal,
    decimal Subtotal,
    IReadOnlyCollection<DiscountResult> Discounts,
    decimal Total);
