using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WoodCap.Data;

public class WoodCapDbContextFactory : IDesignTimeDbContextFactory<WoodCapDbContext>
{
    public WoodCapDbContext CreateDbContext(string[] args)
    {
        WoodCapGlobalFeatureConfigurator.Configure();
        WoodCapModuleExtensionConfigurator.Configure();
        
        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<WoodCapDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));

        return new WoodCapDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}