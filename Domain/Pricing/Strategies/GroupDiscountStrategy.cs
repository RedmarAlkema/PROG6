namespace FestivalTickets.Domain.Pricing.Strategies;

public sealed class GroupDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Calculate(BookingPriceContext context, decimal currentSubtotal)
    {
        if (context.TicketQuantity < 5 || context.Package.Festival is null)
        {
            return new DiscountResult("Group discount", 0);
        }

        var ticketsSubtotal = context.Package.Festival.BasicPrice * context.TicketQuantity;
        return new DiscountResult("Group discount", decimal.Round(ticketsSubtotal * 0.20m, 2));
    }
}
