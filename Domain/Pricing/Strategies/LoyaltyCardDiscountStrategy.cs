namespace FestivalTickets.Domain.Pricing.Strategies;

public sealed class LoyaltyCardDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Calculate(BookingPriceContext context, decimal currentSubtotal)
    {
        return context.HasLoyaltyCard
            ? new DiscountResult("Loyalty membership card discount", decimal.Round(currentSubtotal * 0.10m, 2))
            : new DiscountResult("Loyalty membership card discount", 0);
    }
}
