using FestivalTickets.Web.Repositories;
using FestivalTickets.Web.ViewModels;

namespace FestivalTickets.Web.Services.Profiles;

public sealed class CustomerProfileService
{
    private readonly ICustomerRepository _customers;

    public CustomerProfileService(ICustomerRepository customers)
    {
        _customers = customers;
    }

    public async Task<ProfileViewModel> GetAsync(string userId)
    {
        var customer = await _customers.GetByUserIdAsync(userId);
        return new ProfileViewModel
        {
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email
        };
    }

    public async Task UpdateAsync(string userId, ProfileViewModel model)
    {
        var customer = await _customers.GetByUserIdAsync(userId);
        customer.FirstName = model.FirstName;
        customer.LastName = model.LastName;
        await _customers.SaveChangesAsync();
    }
}
