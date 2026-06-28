using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Repositories;
using FestivalTickets.Web.Security;
using Microsoft.AspNetCore.Identity;

namespace FestivalTickets.Web.Data.Seed;

public sealed class IdentitySeeder
{
    private readonly ICustomerRepository _customers;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentitySeeder(
        ICustomerRepository customers,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task SeedAsync()
    {
        foreach (var role in IdentitySeedData.Roles)
        {
            await EnsureRoleAsync(role);
        }

        foreach (var user in IdentitySeedData.Users)
        {
            await EnsureUserAsync(user);
        }
    }

    private async Task EnsureRoleAsync(string role)
    {
        if (!await _roleManager.RoleExistsAsync(role))
        {
            await _roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private async Task EnsureUserAsync(SeedUser seed)
    {
        var user = await FindOrCreateUserAsync(seed);
        if (!await _userManager.IsInRoleAsync(user, seed.Role))
        {
            await _userManager.AddToRoleAsync(user, seed.Role);
        }

        if (seed.Role == AppRoles.Customer)
        {
            await EnsureCustomerAsync(user, seed);
        }

        if (seed.HasLoyaltyCard)
        {
            await EnsureLoyaltyCardClaimAsync(user);
        }
    }

    private async Task<ApplicationUser> FindOrCreateUserAsync(SeedUser seed)
    {
        var user = await _userManager.FindByEmailAsync(seed.Email);
        if (user is not null)
        {
            return user;
        }

        user = new ApplicationUser
        {
            UserName = seed.Email,
            Email = seed.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, seed.Password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
        }

        return user;
    }

    private async Task EnsureCustomerAsync(ApplicationUser user, SeedUser seed)
    {
        if (await _customers.ExistsForUserAsync(user.Id))
        {
            return;
        }

        _customers.Add(new Customer
        {
            FirstName = seed.FirstName ?? "Festival",
            LastName = seed.LastName ?? "Customer",
            Email = user.Email ?? seed.Email,
            UserId = user.Id
        });
        await _customers.SaveChangesAsync();
    }

    private async Task EnsureLoyaltyCardClaimAsync(ApplicationUser user)
    {
        var claims = await _userManager.GetClaimsAsync(user);
        if (!claims.Any(x => x.Type == AppClaims.LoyaltyCard && x.Value == AppClaims.True))
        {
            await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim(AppClaims.LoyaltyCard, AppClaims.True));
        }
    }
}
