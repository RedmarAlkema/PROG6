using System.ComponentModel.DataAnnotations;

namespace FestivalTickets.Domain.Models;

public class Package
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int FestivalId { get; set; }

    public Festival? Festival { get; set; }

    public ICollection<PackageItem> PackageItems { get; set; } = new List<PackageItem>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
