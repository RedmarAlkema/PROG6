using FestivalTickets.Web.Repositories;
using FestivalTickets.Web.Security;
using FestivalTickets.Web.Services.Accounts;
using FestivalTickets.Web.Services.Bookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FestivalTickets.Web.Controllers;

[Authorize(Roles = AppRoles.Administrator)]
public class AdminController : Controller
{
    private readonly ICustomerRepository _customers;
    private readonly BookingManagementService _bookingManagement;
    private readonly BookingQueryService _bookings;
    private readonly LoyaltyCardService _loyaltyCards;

    public AdminController(
        ICustomerRepository customers,
        BookingManagementService bookingManagement,
        BookingQueryService bookings,
        LoyaltyCardService loyaltyCards)
    {
        _customers = customers;
        _bookingManagement = bookingManagement;
        _bookings = bookings;
        _loyaltyCards = loyaltyCards;
    }

    public async Task<IActionResult> Bookings()
    {
        return View(await _bookings.GetAllAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookings.GetAnyAsync(id);
        return booking is null ? NotFound() : View(booking);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookingManagement.DeleteAsync(id);
        return RedirectToAction(nameof(Bookings));
    }

    public async Task<IActionResult> Customers()
    {
        return View(await _customers.ListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLoyalty(int customerId)
    {
        return await _loyaltyCards.ToggleAsync(customerId)
            ? RedirectToAction(nameof(Customers))
            : NotFound();
    }
}
