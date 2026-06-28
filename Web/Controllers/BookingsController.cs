using FestivalTickets.Web.Extensions;
using FestivalTickets.Web.Security;
using FestivalTickets.Web.Services.Bookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FestivalTickets.Web.Controllers;

[Authorize(Roles = AppRoles.Customer)]
public class BookingsController : Controller
{
    private readonly BookingQueryService _bookings;

    public BookingsController(BookingQueryService bookings)
    {
        _bookings = bookings;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _bookings.GetForCustomerAsync(User.GetUserId() ?? string.Empty));
    }

    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookings.GetCustomerBookingAsync(id, User.GetUserId() ?? string.Empty);
        return booking is null ? NotFound() : View(booking);
    }
}
