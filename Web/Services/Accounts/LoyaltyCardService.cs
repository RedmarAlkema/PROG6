using FestivalTickets.Web.Data;
using FestivalTickets.Web.Repositories;
using FestivalTickets.Web.Security;
using Microsoft.AspNetCore.Identity;

namespace FestivalTickets.Web.Services.Accounts;

public sealed class LoyaltyCardService
{
    private readonly ICustomerRepository _customers;
    private readonly UserManager<ApplicationUser> _userManager;

    public LoyaltyCardService(ICustomerRepository customers, UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _userManager = userManager;
    }

    public async Task<bool> ToggleAsync(int customerId)
    {
        var customer = await _customers.GetByIdAsync(customerId);
        var user = await _userManager.FindByIdAsync(customer.UserId);
        if (user is null)
        {
            return false;
        }

        var claims = await _userManager.GetClaimsAsync(user);
        var claim = claims.SingleOrDefault(x => x.Type == AppClaims.LoyaltyCard);
        if (claim is null)
        {
            await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim(AppClaims.LoyaltyCard, AppClaims.True));
        }
        else
        {
            await _userManager.RemoveClaimAsync(user, claim);
        }

        return true;
    }
}
