using FestivalTickets.Domain.Models;
using FestivalTickets.Domain.Pricing;
using FestivalTickets.Web.Repositories;
using FestivalTickets.Web.ViewModels;

namespace FestivalTickets.Web.Services.BookingWizard;

public sealed class BookingWizardService
{
    private readonly IBookingRepository _bookings;
    private readonly ICatalogRepository _catalog;
    private readonly ICustomerRepository _customers;
    private readonly BookingPriceCalculator _priceCalculator;
    private readonly BookingWizardSession _session;

    public BookingWizardService(
        IBookingRepository bookings,
        ICatalogRepository catalog,
        ICustomerRepository customers,
        BookingPriceCalculator priceCalculator,
        BookingWizardSession session)
    {
        _bookings = bookings;
        _catalog = catalog;
        _customers = customers;
        _priceCalculator = priceCalculator;
        _session = session;
    }

    public async Task<SelectTicketViewModel> BuildTicketStepAsync()
    {
        var state = _session.Current;
        var packages = await _catalog.ListPackagesForFestivalAsync(state.FestivalId);

        return new SelectTicketViewModel
        {
            FestivalId = state.FestivalId,
            PackageId = state.PackageId,
            TicketQuantity = state.TicketQuantity,
            Packages = packages
        };
    }

    public void SaveTicketStep(SelectTicketViewModel model)
    {
        var state = _session.Current;
        state.PackageId = model.PackageId;
        state.TicketQuantity = model.TicketQuantity;
        _session.Save(state);
    }

    public async Task<ExtraItemsViewModel> BuildExtraItemsStepAsync()
    {
        var state = _session.Current;
        var items = await _catalog.ListItemsAsync();
        return new ExtraItemsViewModel
        {
            Items = items.Select(x => new ExtraItemInput
            {
                ItemId = x.Id,
                Name = x.Name,
                Type = x.Type,
                Price = x.Price,
                Quantity = state.ExtraItemQuantities.GetValueOrDefault(x.Id)
            }).ToList()
        };
    }

    public void SaveExtraItemsStep(ExtraItemsViewModel model)
    {
        var state = _session.Current;
        state.ExtraItemQuantities = model.Items
            .Where(x => x.Quantity > 0)
            .ToDictionary(x => x.ItemId, x => x.Quantity);
        _session.Save(state);
    }

    public async Task<InvoiceViewModel> BuildInvoiceAsync(bool hasLoyaltyCard)
    {
        var state = _session.Current;
        var package = await LoadPackageAsync(state.PackageId);
        var extraItems = await LoadExtraItemsAsync(state);
        var price = CalculatePrice(package, state, extraItems, hasLoyaltyCard);

        return new InvoiceViewModel
        {
            Package = package,
            TicketQuantity = state.TicketQuantity,
            ExtraItems = extraItems,
            Price = price
        };
    }

    public async Task<int> ConfirmAsync(string userId, bool hasLoyaltyCard)
    {
        var customer = await _customers.GetByUserIdAsync(userId);
        var invoice = await BuildInvoiceAsync(hasLoyaltyCard);

        var booking = new Booking
        {
            CustomerId = customer.Id,
            PackageId = invoice.Package.Id,
            Quantity = invoice.TicketQuantity,
            BookingDate = DateTime.UtcNow,
            TotalPricePaid = invoice.Price.Total,
            BookingItems = invoice.ExtraItems.Select(x => new BookingItem
            {
                ItemId = x.ItemId,
                Quantity = x.Quantity
            }).ToList()
        };

        _bookings.Add(booking);
        await _bookings.SaveChangesAsync();
        _session.Clear();
        return booking.Id;
    }

    private Task<Package> LoadPackageAsync(int packageId)
    {
        return _catalog.GetPackageForInvoiceAsync(packageId);
    }

    private async Task<List<BookingItem>> LoadExtraItemsAsync(BookingWizardState state)
    {
        var selectedItems = await _catalog.ListItemsByIdsAsync(state.ExtraItemQuantities.Keys);

        return selectedItems.Select(x => new BookingItem
        {
            ItemId = x.Id,
            Item = x,
            Quantity = state.ExtraItemQuantities[x.Id]
        }).ToList();
    }

    private BookingPriceResult CalculatePrice(
        Package package,
        BookingWizardState state,
        IReadOnlyCollection<BookingItem> extraItems,
        bool hasLoyaltyCard)
    {
        return _priceCalculator.Calculate(new BookingPriceContext
        {
            Package = package,
            TicketQuantity = state.TicketQuantity,
            ExtraItems = extraItems,
            BookingDate = DateTime.Today,
            HasLoyaltyCard = hasLoyaltyCard
        });
    }
}
