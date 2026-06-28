using FestivalTickets.Domain.Enums;

namespace FestivalTickets.Domain.Pricing.Strategies;

public sealed class TShirtDiscountStrategy : IDiscountStrategy
{
    public DiscountResult Calculate(BookingPriceContext context, decimal currentSubtotal)
    {
        var items = context.ExtraItems
            .Where(x => x.Item?.Type == ItemType.Merchandise && x.Item.Name.Contains("t-shirt", StringComparison.OrdinalIgnoreCase));

        var discount = items.Sum(x => (x.Quantity / 5) * x.Item!.Price);
        return new DiscountResult("T-shirt discount", decimal.Round(discount, 2));
    }
}
