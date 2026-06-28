using System.ComponentModel.DataAnnotations;
using FestivalTickets.Domain.Enums;

namespace FestivalTickets.Domain.Models;

public class Item
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public ItemType Type { get; set; }

    [Range(0.01, 10000)]
    public decimal Price { get; set; }

    public ICollection<PackageItem> PackageItems { get; set; } = new List<PackageItem>();
    public ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
}
