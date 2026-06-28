using Microsoft.EntityFrameworkCore;
using FestivalTickets.Web.Data.Seed;

namespace FestivalTickets.Web.Data;

public static class DbInitializer
{
    public static async Task MigrateAndSeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var identitySeeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();

        await context.Database.MigrateAsync();
        await identitySeeder.SeedAsync();
    }
}
