using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data;
using FestivalTickets.Web.Repositories;
using FestivalTickets.Web.Security;
using Microsoft.AspNetCore.Identity;

namespace FestivalTickets.Web.Services.Accounts;

public sealed class CustomerRegistrationService
{
    private readonly ICustomerRepository _customers;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerRegistrationService(ICustomerRepository customers, UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _userManager = userManager;
    }

    public async Task<IdentityResult> RegisterAsync(RegisterCustomerRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return result;
        }

        await _userManager.AddToRoleAsync(user, AppRoles.Customer);
        _customers.Add(new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserId = user.Id
        });
        await _customers.SaveChangesAsync();

        return result;
    }
}
