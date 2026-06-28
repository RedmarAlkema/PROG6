using FestivalTickets.Domain.Models;

namespace FestivalTickets.Domain.Pricing;

public sealed class BookingPriceContext
{
    public required Package Package { get; init; }
    public required int TicketQuantity { get; init; }
    public required IReadOnlyCollection<BookingItem> ExtraItems { get; init; }
    public required DateTime BookingDate { get; init; }
    public required bool HasLoyaltyCard { get; init; }
}
