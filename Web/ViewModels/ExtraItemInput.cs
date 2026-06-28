using FestivalTickets.Domain.Enums;

namespace FestivalTickets.Web.ViewModels;

public sealed class ExtraItemInput
{
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ItemType Type { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
