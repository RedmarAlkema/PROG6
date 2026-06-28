using Microsoft.EntityFrameworkCore;

namespace FestivalTickets.Web.Data.Configuration;

public static class ModelBuilderExtensions
{
    public static void DisableCascadeDelete(this ModelBuilder builder)
    {
        foreach (var foreignKey in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
