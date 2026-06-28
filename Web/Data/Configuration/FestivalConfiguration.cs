using FestivalTickets.Domain.Models;
using FestivalTickets.Web.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FestivalTickets.Web.Data.Configuration;

public sealed class FestivalConfiguration : IEntityTypeConfiguration<Festival>
{
    public void Configure(EntityTypeBuilder<Festival> builder)
    {
        builder.Property(x => x.BasicPrice).HasPrecision(10, 2);
        builder.HasIndex(x => new { x.Name, x.StartDate }).IsUnique();
        builder.HasData(CatalogSeedData.Festivals);
    }
}
