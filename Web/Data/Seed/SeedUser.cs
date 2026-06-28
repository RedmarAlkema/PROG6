namespace FestivalTickets.Web.Data.Seed;

public sealed record SeedUser(
    string Email,
    string Password,
    string Role,
    string? FirstName = null,
    string? LastName = null,
    bool HasLoyaltyCard = false);
