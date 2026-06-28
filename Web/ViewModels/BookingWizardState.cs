namespace FestivalTickets.Web.ViewModels;

public sealed class BookingWizardState
{
    public int FestivalId { get; set; }
    public int PackageId { get; set; }
    public int TicketQuantity { get; set; } = 1;
    public Dictionary<int, int> ExtraItemQuantities { get; set; } = [];
}
