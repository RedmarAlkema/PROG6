using System.ComponentModel.DataAnnotations;
using FestivalTickets.Domain.Models;

namespace FestivalTickets.Web.ViewModels;

public sealed class SelectTicketViewModel
{
    [Required]
    public int FestivalId { get; set; }

    [Required]
    public int PackageId { get; set; }

    [Range(1, 500)]
    public int TicketQuantity { get; set; } = 1;

    public IReadOnlyCollection<Package> Packages { get; set; } = [];
}
