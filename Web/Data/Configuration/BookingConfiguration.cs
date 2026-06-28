using FestivalTickets.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FestivalTickets.Web.Data.Configuration;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.Property(x => x.TotalPricePaid).HasPrecision(10, 2);
        builder.HasIndex(x => new { x.CustomerId, x.BookingDate });
    }
}
