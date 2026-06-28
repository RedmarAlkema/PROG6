using FestivalTickets.Web.Repositories;

namespace FestivalTickets.Web.Services.Bookings;

public sealed class BookingManagementService
{
    private readonly IBookingRepository _bookings;

    public BookingManagementService(IBookingRepository bookings)
    {
        _bookings = bookings;
    }

    public async Task DeleteAsync(int bookingId)
    {
        var booking = await _bookings.GetWithItemsAsync(bookingId);

        if (booking is null)
        {
            return;
        }

        _bookings.DeleteItems(booking.BookingItems);
        _bookings.Delete(booking);
        await _bookings.SaveChangesAsync();
    }
}
