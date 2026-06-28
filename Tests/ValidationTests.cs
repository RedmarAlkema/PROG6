using System.ComponentModel.DataAnnotations;
using FestivalTickets.Domain.Models;

namespace FestivalTickets.Tests;

public class ValidationTests
{
    [Fact]
    public void Festival_WithEndDateBeforeStartDate_IsInvalid()
    {
        var festival = ValidFestival();
        festival.EndDate = festival.StartDate.AddDays(-1);

        var results = Validate(festival);

        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Festival.EndDate)));
    }

    [Fact]
    public void Booking_WithZeroQuantity_IsInvalid()
    {
        var booking = new Booking
        {
            PackageId = 1,
            CustomerId = 1,
            Quantity = 0
        };

        var results = Validate(booking);

        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Booking.Quantity)));
    }

    private static Festival ValidFestival()
    {
        return new Festival
        {
            Name = "Future Fest",
            Place = "Tilburg",
            Logo = "/images/future.png",
            Description = "A future festival with enough detail for model validation.",
            BasicPrice = 50,
            StartDate = DateTime.Today.AddMonths(8),
            EndDate = DateTime.Today.AddMonths(8).AddDays(2)
        };
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}
