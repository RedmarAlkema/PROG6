using FestivalTickets.Web.Security;

namespace FestivalTickets.Web.Data.Seed;

public static class IdentitySeedData
{
    public static IReadOnlyCollection<string> Roles =>
    [
        AppRoles.Administrator,
        AppRoles.Customer
    ];

    public static IReadOnlyCollection<SeedUser> Users =>
    [
        new("admin@festival.test", "Admin123!", AppRoles.Administrator),
        new("loyalty@festival.test", "Customer123!", AppRoles.Customer, "Lara", "Loyalty", true),
        new("customer@festival.test", "Customer123!", AppRoles.Customer, "Chris", "Customer")
    ];
}
