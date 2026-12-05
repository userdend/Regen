using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Regen.Data;

public class RegenContextFactory : IDesignTimeDbContextFactory<RegenContext>
{
    public RegenContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<RegenContext>();

        var connectionString =
            configuration.GetConnectionString("RegenContext")
            ?? "Host=localhost;Database=regen;Username=postgres;Password=postgres";

        optionsBuilder.UseNpgsql(connectionString);

        return new RegenContext(optionsBuilder.Options);
    }
}