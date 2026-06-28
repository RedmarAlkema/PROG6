using FestivalTickets.Domain.Enums;
using FestivalTickets.Domain.Models;
using FestivalTickets.Domain.Pricing;
using FestivalTickets.Domain.Pricing.Strategies;

namespace FestivalTickets.Tests;

public class BookingPriceCalculatorTests
{
    private static readonly BookingPriceCalculator Calculator = new([
        new EarlyBirdDiscountStrategy(),
        new GroupDiscountStrategy(),
        new TShirtDiscountStrategy(),
        new LoyaltyCardDiscountStrategy()
    ]);

    [Fact]
    public void Calculate_AppliesGroupAndEarlyBirdDiscounts()
    {
        var result = Calculator.Calculate(new BookingPriceContext
        {
            Package = CreatePackage(),
            TicketQuantity = 5,
            ExtraItems = [],
            BookingDate = new DateTime(2026, 1, 1),
            HasLoyaltyCard = false
        });

        Assert.Equal(250, result.Subtotal);
        Assert.Contains(result.Discounts, x => x.Name == "Early bird discount" && x.Amount == 37.50m);
        Assert.Contains(result.Discounts, x => x.Name == "Group discount" && x.Amount == 50m);
        Assert.Equal(162.50m, result.Total);
    }

    [Fact]
    public void Calculate_AppliesBuyFourGetOneFreeTShirtDiscount()
    {
        var shirt = new Item { Id = 1, Name = "t-shirt size L", Type = ItemType.Merchandise, Price = 20 };
        var result = Calculator.Calculate(new BookingPriceContext
        {
            Package = CreatePackage(),
            TicketQuantity = 1,
            ExtraItems = [new BookingItem { Item = shirt, ItemId = shirt.Id, Quantity = 5 }],
            BookingDate = new DateTime(2026, 8, 1),
            HasLoyaltyCard = false
        });

        Assert.Contains(result.Discounts, x => x.Name == "T-shirt discount" && x.Amount == 20);
        Assert.Equal(130, result.Total);
    }

    [Fact]
    public void Calculate_AppliesLoyaltyDiscountToRunningTotal()
    {
        var result = Calculator.Calculate(new BookingPriceContext
        {
            Package = CreatePackage(),
            TicketQuantity = 1,
            ExtraItems = [],
            BookingDate = new DateTime(2026, 8, 1),
            HasLoyaltyCard = true
        });

        Assert.Contains(result.Discounts, x => x.Name == "Loyalty membership card discount" && x.Amount == 5);
        Assert.Equal(45, result.Total);
    }

    private static Package CreatePackage()
    {
        return new Package
        {
            Id = 1,
            Name = "Budget deal",
            Festival = new Festival
            {
                Id = 1,
                Name = "Intents",
                Place = "Oisterwijk",
                Description = "A three day allround festival with a strong focus on harder styles.",
                BasicPrice = 50,
                StartDate = new DateTime(2026, 12, 5),
                EndDate = new DateTime(2026, 12, 7)
            }
        };
    }
}
