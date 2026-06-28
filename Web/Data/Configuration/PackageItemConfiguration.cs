using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FestivalTickets.Web.Data.Configuration;

public sealed class PackageItemConfiguration : IEntityTypeConfiguration<PackageItem>
{
    public void Configure(EntityTypeBuilder<PackageItem> builder)
    {
        builder.HasKey(x => new { x.PackageId, x.ItemId });
        builder.HasData(CatalogSeedData.PackageItems);
    }
}
