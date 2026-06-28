using System.ComponentModel.DataAnnotations;

namespace FestivalTickets.Domain.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public int PackageId { get; set; }

    public Package? Package { get; set; }

    [Range(1, 500)]
    public int Quantity { get; set; }

    [Required]
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    [Range(0, 1000000)]
    public decimal TotalPricePaid { get; set; }

    public ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
}
