using FestivalTickets.Web.Extensions;
using FestivalTickets.Web.Security;
using FestivalTickets.Web.Services.BookingWizard;
using FestivalTickets.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FestivalTickets.Web.Controllers;

public class BookingWizardController : Controller
{
    private readonly BookingWizardService _wizard;
    private readonly BookingWizardSession _session;

    public BookingWizardController(BookingWizardService wizard, BookingWizardSession session)
    {
        _wizard = wizard;
        _session = session;
    }

    public IActionResult Start(int festivalId)
    {
        _session.Start(festivalId);
        return RedirectToAction(nameof(SelectTicket));
    }

    public async Task<IActionResult> SelectTicket()
    {
        return View(await _wizard.BuildTicketStepAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SelectTicket(SelectTicketViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(SelectTicket));
        }

        _wizard.SaveTicketStep(model);
        return RedirectToAction(nameof(ExtraItems));
    }

    public async Task<IActionResult> ExtraItems()
    {
        return View(await _wizard.BuildExtraItemsStepAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ExtraItems(ExtraItemsViewModel model)
    {
        _wizard.SaveExtraItemsStep(model);
        return RedirectToAction(nameof(Authentication));
    }

    public IActionResult Authentication()
    {
        if (User.Identity?.IsAuthenticated == true && User.IsInRole(AppRoles.Customer))
        {
            return RedirectToAction(nameof(Confirm));
        }

        return View();
    }

    [Authorize(Roles = AppRoles.Customer)]
    public async Task<IActionResult> Confirm()
    {
        return View(await _wizard.BuildInvoiceAsync(User.HasClaim(AppClaims.LoyaltyCard, AppClaims.True)));
    }

    [HttpPost, Authorize(Roles = AppRoles.Customer), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmBooking()
    {
        var bookingId = await _wizard.ConfirmAsync(
            User.GetUserId() ?? string.Empty,
            User.HasClaim(AppClaims.LoyaltyCard, AppClaims.True));

        return RedirectToAction("Details", "Bookings", new { id = bookingId });
    }

    public IActionResult Cancel()
    {
        _session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
