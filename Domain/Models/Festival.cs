using System.ComponentModel.DataAnnotations;
using FestivalTickets.Domain.Validation;

namespace FestivalTickets.Domain.Models;

public class Festival : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 2)]
    public string Place { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Logo { get; set; } = "/images/festival-placeholder.png";

    [Required, StringLength(600, MinimumLength = 20)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 10000)]
    public decimal BasicPrice { get; set; }

    [FutureDate]
    public DateTime StartDate { get; set; }

    [FutureDate]
    public DateTime EndDate { get; set; }

    public ICollection<Package> Packages { get; set; } = new List<Package>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate.Date < StartDate.Date)
        {
            yield return new ValidationResult("End date must be on or after the start date.", [nameof(EndDate)]);
        }
    }
}
