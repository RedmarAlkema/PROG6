using FestivalTickets.Domain.Pricing;
using FestivalTickets.Domain.Pricing.Strategies;
using FestivalTickets.Web.Data;
using FestivalTickets.Web.Data.Seed;
using FestivalTickets.Web.Services.Accounts;
using FestivalTickets.Web.Services.Bookings;
using FestivalTickets.Web.Services.BookingWizard;
using FestivalTickets.Web.Services.Profiles;
using FestivalTickets.Web.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FestivalTickets.Web.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFestivalTicketsApp(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        services
            .AddDefaultIdentity<ApplicationUser>(ConfigureIdentity)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddControllersWithViews();
        services.AddRazorPages();
        services.AddSession();
        services.AddHttpContextAccessor();
        services.AddApplicationServices();

        return services;
    }

    private static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IdentitySeeder>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<BookingWizardSession>();
        services.AddScoped<BookingWizardService>();
        services.AddScoped<BookingQueryService>();
        services.AddScoped<BookingManagementService>();
        services.AddScoped<CustomerProfileService>();
        services.AddScoped<CustomerRegistrationService>();
        services.AddScoped<LoyaltyCardService>();
        services.AddScoped<IDiscountStrategy, EarlyBirdDiscountStrategy>();
        services.AddScoped<IDiscountStrategy, GroupDiscountStrategy>();
        services.AddScoped<IDiscountStrategy, TShirtDiscountStrategy>();
        services.AddScoped<IDiscountStrategy, LoyaltyCardDiscountStrategy>();
        services.AddScoped<BookingPriceCalculator>();
    }

    private static void ConfigureIdentity(IdentityOptions options)
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
    }
}
