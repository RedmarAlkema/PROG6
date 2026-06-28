using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace FestivalTickets.Web.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Customer>> ListAsync()
    {
        return _context.Customers.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync();
    }

    public Task<Customer> GetByUserIdAsync(string userId)
    {
        return _context.Customers.SingleAsync(x => x.UserId == userId);
    }

    public Task<Customer> GetByIdAsync(int id)
    {
        return _context.Customers.SingleAsync(x => x.Id == id);
    }

    public Task<bool> ExistsForUserAsync(string userId)
    {
        return _context.Customers.AnyAsync(x => x.UserId == userId);
    }

    public void Add(Customer customer)
    {
        _context.Customers.Add(customer);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
