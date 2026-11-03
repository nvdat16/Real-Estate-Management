using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bds.Infrastructure.RealEstate.Contexts;

public sealed class RealEstateDesignTimeFactory : IDesignTimeDbContextFactory<RealEstateContext>
{
    public RealEstateContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Host=localhost;Database=bds_website;Username=bds;Password=design-time-only";
        var options = new DbContextOptionsBuilder<RealEstateContext>()
            .UseNpgsql(connection, pg => pg.MigrationsHistoryTable("__EFMigrationsHistory", RealEstateContext.Schema))
            .UseSnakeCaseNamingConvention().Options;
        return new RealEstateContext(options);
    }
}
