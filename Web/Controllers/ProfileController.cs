using FestivalTickets.Web.Extensions;
using FestivalTickets.Web.Security;
using FestivalTickets.Web.Services.Profiles;
using FestivalTickets.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FestivalTickets.Web.Controllers;

[Authorize(Roles = AppRoles.Customer)]
public class ProfileController : Controller
{
    private readonly CustomerProfileService _profiles;

    public ProfileController(CustomerProfileService profiles)
    {
        _profiles = profiles;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _profiles.GetAsync(User.GetUserId() ?? string.Empty));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _profiles.UpdateAsync(User.GetUserId() ?? string.Empty, model);
        ViewData["Saved"] = true;
        return View(model);
    }
}
