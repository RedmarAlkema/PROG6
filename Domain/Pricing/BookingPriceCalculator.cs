namespace FestivalTickets.Domain.Pricing;

public sealed class BookingPriceCalculator
{
    private readonly IReadOnlyCollection<IDiscountStrategy> _discountStrategies;

    public BookingPriceCalculator(IEnumerable<IDiscountStrategy> discountStrategies)
    {
        _discountStrategies = discountStrategies.ToList();
    }

    public BookingPriceResult Calculate(BookingPriceContext context)
    {
        if (context.TicketQuantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(context.TicketQuantity), "Ticket quantity must be greater than zero.");
        }

        var festival = context.Package.Festival ?? throw new InvalidOperationException("Package must include a festival.");
        var packageItems = context.Package.PackageItems.Sum(x => (x.Item?.Price ?? 0) * x.Quantity);
        var ticketSubtotal = (festival.BasicPrice + packageItems) * context.TicketQuantity;
        var extraItemsSubtotal = context.ExtraItems.Sum(x => (x.Item?.Price ?? 0) * x.Quantity);
        var subtotal = ticketSubtotal + extraItemsSubtotal;

        var discounts = new List<DiscountResult>();
        var runningTotal = subtotal;
        foreach (var strategy in _discountStrategies)
        {
            var discount = strategy.Calculate(context, runningTotal);
            if (discount.Amount > 0)
            {
                discounts.Add(discount);
                runningTotal -= discount.Amount;
            }
        }

        return new BookingPriceResult(
            decimal.Round(ticketSubtotal, 2),
            decimal.Round(extraItemsSubtotal, 2),
            decimal.Round(subtotal, 2),
            discounts,
            decimal.Round(Math.Max(0, runningTotal), 2));
    }
}
