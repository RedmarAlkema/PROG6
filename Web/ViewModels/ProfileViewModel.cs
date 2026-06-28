using System.ComponentModel.DataAnnotations;

namespace FestivalTickets.Web.ViewModels;

public sealed class ProfileViewModel
{
    [Required, StringLength(60, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
