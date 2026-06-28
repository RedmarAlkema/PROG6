using FestivalTickets.Web.Data;
using FestivalTickets.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FestivalTickets.Web.Controllers;

public class FestivalsController : Controller
{
    private readonly ApplicationDbContext _context;

    public FestivalsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(DateTime? from, DateTime? until)
    {
        var query = _context.Festivals
            .Include(x => x.Packages)
            .Where(x => x.StartDate.Date > DateTime.Today);

        if (from.HasValue)
        {
            query = query.Where(x => x.StartDate.Date >= from.Value.Date);
        }

        if (until.HasValue)
        {
            query = query.Where(x => x.StartDate.Date <= until.Value.Date);
        }

        var model = new FestivalFilterViewModel
        {
            From = from,
            Until = until,
            Festivals = await query.OrderBy(x => x.StartDate).ToListAsync()
        };

        return View(model);
    }
}
