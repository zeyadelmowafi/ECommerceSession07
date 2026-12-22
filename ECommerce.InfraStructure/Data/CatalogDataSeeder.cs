using System.Text.Json;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.InfraStructure.Data;

internal sealed class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedDataAsync(CancellationToken cancellationToken = default)
    {
        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pendingMigrations.Any())
            await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Products.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Catalog database is already seeded.");
            return;
        }
        var seedDirectory = Path.Combine(AppContext.BaseDirectory, "SeedData");
        var brands = await ReadSeedFileAsync<BrandSeed>(seedDirectory, "brands.json", cancellationToken);
        var types = await ReadSeedFileAsync<TypeSeed>(seedDirectory, "types.json", cancellationToken);
        var products = await ReadSeedFileAsync<ProductSeed>(seedDirectory, "products.json", cancellationToken);

        var existingBrandNames = await dbContext.ProductBrands.Select(x => x.Name).ToListAsync(cancellationToken);
        var existingTypeNames = await dbContext.ProductTypes.Select(x => x.Name).ToListAsync(cancellationToken);
        dbContext.ProductBrands.AddRange(brands
            .Where(x => !existingBrandNames.Contains(x.Name))
            .Select(x => new ProductBrand { Name = x.Name }));
        dbContext.ProductTypes.AddRange(types
            .Where(x => !existingTypeNames.Contains(x.Name))
            .Select(x => new ProductType { Name = x.Name }));
        var rowsAdded = await dbContext.SaveChangesAsync(cancellationToken);

        var persistedBrandIds = await dbContext.ProductBrands.ToDictionaryAsync(x => x.Name, x => x.Id, cancellationToken);
        var persistedTypeIds = await dbContext.ProductTypes.ToDictionaryAsync(x => x.Name, x => x.Id, cancellationToken);
        var brandIds = brands.ToDictionary(x => x.Id, x => persistedBrandIds[x.Name]);
        var typeIds = types.ToDictionary(x => x.Id, x => persistedTypeIds[x.Name]);

        dbContext.Products.AddRange(products.Select(x => new Product
        {
            Name = x.Name, Description = x.Description, Price = x.Price, PictureUrl = x.PictureUrl,
            BrandId = brandIds[x.BrandId], TypeId = typeIds[x.TypeId]
        }));
        rowsAdded += await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Catalog seeding added {RowsAdded} rows.", rowsAdded);
    }

    private static async Task<List<T>> ReadSeedFileAsync<T>(string directory, string fileName, CancellationToken cancellationToken)
    {
        var path = Path.Combine(directory, fileName);
        if (!File.Exists(path)) throw new FileNotFoundException($"Required catalog seed file was not found: {path}", path);
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions, cancellationToken)
            ?? throw new InvalidDataException($"Catalog seed file is empty or invalid: {path}");
    }

    private sealed record BrandSeed(int Id, string Name);
    private sealed record TypeSeed(int Id, string Name);
    private sealed record ProductSeed(string Name, string Description, decimal Price, string PictureUrl, int BrandId, int TypeId);
}
