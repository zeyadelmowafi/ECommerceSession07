using ECommerce.Domain.Contracts;

namespace ECommerce.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task<WebApplication> SeedAndMigrateDataAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;

        var catalogSeeder = services.GetRequiredKeyedService<IDataSeeder>("Catalog");
        await catalogSeeder.SeedDataAsync();

        var identitySeeder = services.GetRequiredKeyedService<IDataSeeder>("Identity");
        await identitySeeder.SeedDataAsync();

        return app;
    }
}
