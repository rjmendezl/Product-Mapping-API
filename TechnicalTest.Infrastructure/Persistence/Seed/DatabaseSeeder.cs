
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Domain.Enums;
using TechnicalTest.Infrastructure.Persistence;

namespace TechnicalTest.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        // Seed initial products
        var products = new[]
        {
            new PosProduct("P-100", "Hamburguesa clásica", 6.50m, true),
            new PosProduct("P-101", "Papas medianas", 2.75m, true),
            new PosProduct("P-102", "Refresco mediano", 1.95m, true),
            new PosProduct("P-103", "Combo familiar", 18.00m, true),
            new PosProduct("P-104", "Ensalada de temporada", 5.25m, false)
        };

        // Check for existing products to avoid duplicates
        var existingProductIds = await dbContext.PosProducts
            .Select(product => product.Id)
            .ToListAsync(cancellationToken);

        // Create a HashSet for faster lookups
        var existingIds = existingProductIds.ToHashSet();

        // Identify products that are missing in the database
        var missingProducts = products
            .Where(product => !existingIds.Contains(product.Id))
            .ToList();

        // Add missing products to the database
        if (missingProducts.Count > 0)
        {
            dbContext.PosProducts.AddRange(missingProducts);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        // Preserve the historical mapping even though P-104 is inactive.
        var historicalMappingExists = await dbContext.ProductMappings
            .AnyAsync(mapping =>
                mapping.StoreId == "STORE-1" &&
                mapping.Provider == DeliveryProvider.UberEats &&
                mapping.ExternalItemId == "UE-OLD-9",
                cancellationToken);

        if (!historicalMappingExists)
        {
            var historicalMapping = new ProductMapping(
                "STORE-1",
                DeliveryProvider.UberEats,
                "UE-OLD-9",
                "P-104",
                new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc));

            dbContext.ProductMappings.Add(historicalMapping);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
