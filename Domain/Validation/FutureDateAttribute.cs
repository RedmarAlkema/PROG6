using System.ComponentModel.DataAnnotations;

namespace FestivalTickets.Domain.Validation;

public sealed class FutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is DateTime date && date.Date > DateTime.Today;
    }
}
