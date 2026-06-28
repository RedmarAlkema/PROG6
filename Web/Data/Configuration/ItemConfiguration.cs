using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FestivalTickets.Web.Data.Configuration;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.Property(x => x.Price).HasPrecision(10, 2);
        builder.HasIndex(x => new { x.Type, x.Name }).IsUnique();
        builder.HasData(CatalogSeedData.Items);
    }
}
