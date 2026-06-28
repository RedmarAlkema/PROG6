using FestivalTickets.Domain.Models;

namespace FestivalTickets.Web.ViewModels;

public sealed class FestivalFilterViewModel
{
    public DateTime? From { get; set; }
    public DateTime? Until { get; set; }
    public IReadOnlyCollection<Festival> Festivals { get; set; } = [];
}
