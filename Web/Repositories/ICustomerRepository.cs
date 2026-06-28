using FestivalTickets.Domain.Models;

namespace FestivalTickets.Web.Repositories;

public interface ICustomerRepository
{
    Task<List<Customer>> ListAsync();
    Task<Customer> GetByUserIdAsync(string userId);
    Task<Customer> GetByIdAsync(int id);
    Task<bool> ExistsForUserAsync(string userId);
    void Add(Customer customer);
    Task SaveChangesAsync();
}
