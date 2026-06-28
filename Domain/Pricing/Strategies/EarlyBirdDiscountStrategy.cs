namespace FestivalTickets.Domain.Pricing.Strategies;

public sealed class EarlyBirdDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Calculate(BookingPriceContext context, decimal currentSubtotal)
    {
        var festival = context.Package.Festival;
        if (festival is null || context.BookingDate.Date > festival.StartDate.Date.AddMonths(-5))
        {
            return new DiscountResult("Early bird discount", 0);
        }

        var ticketsSubtotal = festival.BasicPrice * context.TicketQuantity;
        return new DiscountResult("Early bird discount", decimal.Round(ticketsSubtotal * 0.15m, 2));
    }
}
