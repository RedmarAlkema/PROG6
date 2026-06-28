using FestivalTickets.Domain.Enums;
using FestivalTickets.Domain.Models;

namespace FestivalTickets.Web.Data.Seed;

public static class CatalogSeedData
{
    public static IEnumerable<Festival> Festivals =>
    [
        new()
        {
            Id = 1,
            Name = "Intents",
            Place = "Oisterwijk",
            Logo = "/images/intents.png",
            Description = "A three day allround festival with a strong focus on the harder styles.",
            BasicPrice = 50,
            StartDate = new DateTime(2026, 12, 5),
            EndDate = new DateTime(2026, 12, 7)
        },
        new()
        {
            Id = 2,
            Name = "Summer Pulse",
            Place = "Tilburg",
            Logo = "/images/summer-pulse.png",
            Description = "A colorful summer festival with live acts, food courts and late night dance stages.",
            BasicPrice = 65,
            StartDate = new DateTime(2027, 7, 10),
            EndDate = new DateTime(2027, 7, 12)
        }
    ];

    public static IEnumerable<Item> Items => Enum.GetValues<ItemType>()
        .SelectMany((type, index) => CreateItems(type, index * 3 + 1));

    public static IEnumerable<Package> Packages =>
    [
        new() { Id = 1, FestivalId = 1, Name = "Budget deal" },
        new() { Id = 2, FestivalId = 1, Name = "T-shirt bundle" },
        new() { Id = 3, FestivalId = 1, Name = "Ultimate Experience" },
        new() { Id = 4, FestivalId = 2, Name = "Entry only" },
        new() { Id = 5, FestivalId = 2, Name = "Fan ticket" },
        new() { Id = 6, FestivalId = 2, Name = "Weekend Plus" }
    ];

    public static IEnumerable<PackageItem> PackageItems =>
    [
        new() { PackageId = 2, ItemId = 11, Quantity = 1 },
        new() { PackageId = 3, ItemId = 2, Quantity = 1 },
        new() { PackageId = 3, ItemId = 8, Quantity = 1 },
        new() { PackageId = 3, ItemId = 14, Quantity = 1 },
        new() { PackageId = 5, ItemId = 11, Quantity = 1 },
        new() { PackageId = 6, ItemId = 3, Quantity = 1 },
        new() { PackageId = 6, ItemId = 9, Quantity = 1 },
        new() { PackageId = 6, ItemId = 15, Quantity = 1 }
    ];

    private static IEnumerable<Item> CreateItems(ItemType type, int firstId)
    {
        yield return new Item { Id = firstId, Type = type, Name = $"{type} standard", Price = 12.50m };
        yield return new Item { Id = firstId + 1, Type = type, Name = type == ItemType.Merchandise ? "t-shirt size L" : $"{type} plus", Price = 25m };
        yield return new Item { Id = firstId + 2, Type = type, Name = $"{type} premium", Price = 45m };
    }
}
