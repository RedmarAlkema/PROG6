namespace FestivalTickets.Web.Services.Accounts;

public sealed record RegisterCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password);
