using FestivalTickets.Domain.Models;
using FestivalTickets.Domain.Pricing;

namespace FestivalTickets.Web.ViewModels;

public sealed class InvoiceViewModel
{
    public Package Package { get; set; } = new();
    public int TicketQuantity { get; set; }
    public IReadOnlyCollection<BookingItem> ExtraItems { get; set; } = [];
    public BookingPriceResult Price { get; set; } = new(0, 0, 0, [], 0);
}
