using FestivalTickets.Domain.Models;

namespace FestivalTickets.Web.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> ListForCustomerAsync(string userId);
    Task<List<Booking>> ListAllAsync();
    Task<Booking?> GetInvoiceForCustomerAsync(int bookingId, string userId);
    Task<Booking?> GetInvoiceAsync(int bookingId);
    Task<Booking?> GetWithItemsAsync(int bookingId);
    void Add(Booking booking);
    void Delete(Booking booking);
    void DeleteItems(IEnumerable<BookingItem> items);
    Task SaveChangesAsync();
}
