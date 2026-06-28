namespace FestivalTickets.Domain.Pricing;

public interface IDiscountStrategy
{
    DiscountResult Calculate(BookingPriceContext context, decimal currentSubtotal);
}
