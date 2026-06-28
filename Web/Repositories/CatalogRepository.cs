using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace FestivalTickets.Web.Repositories;

public sealed class CatalogRepository : ICatalogRepository
{
    private readonly ApplicationDbContext _context;

    public CatalogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Package>> ListPackagesForFestivalAsync(int festivalId)
    {
        return PackageInvoiceQuery().Where(x => x.FestivalId == festivalId).ToListAsync();
    }

    public Task<List<Item>> ListItemsAsync()
    {
        return _context.Items.OrderBy(x => x.Type).ThenBy(x => x.Name).ToListAsync();
    }

    public Task<Package> GetPackageForInvoiceAsync(int packageId)
    {
        return PackageInvoiceQuery().SingleAsync(x => x.Id == packageId);
    }

    public Task<List<Item>> ListItemsByIdsAsync(IEnumerable<int> itemIds)
    {
        return _context.Items.Where(x => itemIds.Contains(x.Id)).ToListAsync();
    }

    private IQueryable<Package> PackageInvoiceQuery()
    {
        return _context.Packages
            .Include(x => x.Festival)
            .Include(x => x.PackageItems).ThenInclude(x => x.Item);
    }
}
