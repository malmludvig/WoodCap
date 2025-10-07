using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace WoodCap.Data;

public class WoodCapDbSchemaMigrator : ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public WoodCapDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        
        /* We intentionally resolving the WoodCapDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<WoodCapDbContext>()
            .Database
            .MigrateAsync();

    }
}
