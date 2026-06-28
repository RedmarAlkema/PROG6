using System.ComponentModel.DataAnnotations;

namespace FestivalTickets.Domain.Models;

public class BookingItem
{
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}
