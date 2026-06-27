using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoParts.Data.Context;

public class AutoPartsDbContextFactory : IDesignTimeDbContextFactory<AutoPartsDbContext>
{
    public AutoPartsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AutoPartsDbContext>();

        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=AutoPartsDb;Username=postgres;Password=159753";

        optionsBuilder.UseNpgsql(connectionString);

        return new AutoPartsDbContext(optionsBuilder.Options);
    }
}
