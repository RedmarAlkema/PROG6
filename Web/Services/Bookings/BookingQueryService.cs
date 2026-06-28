using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Repositories;

namespace FestivalTickets.Web.Services.Bookings;

public sealed class BookingQueryService
{
    private readonly IBookingRepository _bookings;

    public BookingQueryService(IBookingRepository bookings)
    {
        _bookings = bookings;
    }

    public Task<List<Booking>> GetForCustomerAsync(string userId)
    {
        return _bookings.ListForCustomerAsync(userId);
    }

    public Task<Booking?> GetCustomerBookingAsync(int bookingId, string userId)
    {
        return _bookings.GetInvoiceForCustomerAsync(bookingId, userId);
    }

    public Task<List<Booking>> GetAllAsync()
    {
        return _bookings.ListAllAsync();
    }

    public Task<Booking?> GetAnyAsync(int bookingId)
    {
        return _bookings.GetInvoiceAsync(bookingId);
    }
}
