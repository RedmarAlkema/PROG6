using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace FestivalTickets.Web.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Booking>> ListForCustomerAsync(string userId)
    {
        return BaseListQuery()
            .Where(x => x.Customer!.UserId == userId)
            .ToListAsync();
    }

    public Task<List<Booking>> ListAllAsync()
    {
        return BaseListQuery().ToListAsync();
    }

    public Task<Booking?> GetInvoiceForCustomerAsync(int bookingId, string userId)
    {
        return InvoiceQuery().SingleOrDefaultAsync(x => x.Id == bookingId && x.Customer!.UserId == userId);
    }

    public Task<Booking?> GetInvoiceAsync(int bookingId)
    {
        return InvoiceQuery().SingleOrDefaultAsync(x => x.Id == bookingId);
    }

    public Task<Booking?> GetWithItemsAsync(int bookingId)
    {
        return _context.Bookings.Include(x => x.BookingItems).SingleOrDefaultAsync(x => x.Id == bookingId);
    }

    public void Add(Booking booking)
    {
        _context.Bookings.Add(booking);
    }

    public void Delete(Booking booking)
    {
        _context.Bookings.Remove(booking);
    }

    public void DeleteItems(IEnumerable<BookingItem> items)
    {
        _context.BookingItems.RemoveRange(items);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    private IQueryable<Booking> BaseListQuery()
    {
        return _context.Bookings
            .Include(x => x.Customer)
            .Include(x => x.Package).ThenInclude(x => x!.Festival)
            .OrderByDescending(x => x.BookingDate);
    }

    private IQueryable<Booking> InvoiceQuery()
    {
        return _context.Bookings
            .Include(x => x.Customer)
            .Include(x => x.Package).ThenInclude(x => x!.Festival)
            .Include(x => x.Package).ThenInclude(x => x!.PackageItems).ThenInclude(x => x.Item)
            .Include(x => x.BookingItems).ThenInclude(x => x.Item);
    }
}
