using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FestivalTickets.Web.Data.Configuration;

public sealed class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.HasIndex(x => new { x.FestivalId, x.Name }).IsUnique();
        builder.HasData(CatalogSeedData.Packages);
    }
}
