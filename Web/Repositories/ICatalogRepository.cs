using FestivalTickets.Domain.Models;

namespace FestivalTickets.Web.Repositories;

public interface ICatalogRepository
{
    Task<List<Package>> ListPackagesForFestivalAsync(int festivalId);
    Task<List<Item>> ListItemsAsync();
    Task<Package> GetPackageForInvoiceAsync(int packageId);
    Task<List<Item>> ListItemsByIdsAsync(IEnumerable<int> itemIds);
}
