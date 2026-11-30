
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Domain.Enums;
using TechnicalTest.Infrastructure.Persistence;

namespace TechnicalTest.Infrastructure.Repositories;

public class ProductMappingRepository : IProductMappingRepository
{
    // Receives the EF Core DbContext through dependency injection
    private readonly AppDbContext _dbContext;

    public ProductMappingRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Insert a mapping while preventing duplicates
    public async Task<bool> TryAddAsync(
        ProductMapping mapping,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.OpenConnectionAsync(cancellationToken);

        try
        {
            var connection = (SqliteConnection)
                _dbContext.Database.GetDbConnection();

            // Acquire the SQLite write lock before checking for duplicates.
            using var sqliteTransaction =
                connection.BeginTransaction(deferred: false);

            await using var transaction =
                await _dbContext.Database.UseTransactionAsync(
                    sqliteTransaction,
                    cancellationToken);

            var alreadyExists = await _dbContext.ProductMappings
                .AnyAsync(existing =>
                    existing.StoreId == mapping.StoreId &&
                    existing.Provider == mapping.Provider &&
                    existing.ExternalItemId == mapping.ExternalItemId,
                    cancellationToken);

            if (alreadyExists)
                return false;

            _dbContext.ProductMappings.Add(mapping);

            await _dbContext.SaveChangesAsync(cancellationToken);

            await transaction!.CommitAsync(cancellationToken);

            return true;
        }
        finally
        {
            await _dbContext.Database.CloseConnectionAsync();
        }
    }

    // Retrieves a mapping by its database-generated ID. Returns null if it doesn't exist.
    public async Task<ProductMapping?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProductMappings
            .AsNoTracking()
            .FirstOrDefaultAsync(
                mapping => mapping.Id == id,
                cancellationToken);
    }

    // Builds an IQueryable so filters are applied in the database rather than in memory.
    public async Task<(IReadOnlyList<ProductMapping> Items, int Total)>
        GetPagedAsync(
            string? storeId,
            DeliveryProvider? provider,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
    {
        IQueryable<ProductMapping> query = _dbContext.ProductMappings
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(storeId))
        {
            query = query.Where(mapping => mapping.StoreId == storeId);
        }

        if (provider.HasValue)
        {
            query = query.Where(
                mapping => mapping.Provider == provider.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(mapping => mapping.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    // Retrieves all mappings matching the requested store, provider, and external IDs in one database query.
    // This avoids executing a query for every individual item during resolution.
    public async Task<IReadOnlyList<ProductMapping>>
        GetByExternalItemIdsAsync(
            string storeId,
            DeliveryProvider provider,
            IReadOnlyCollection<string> externalItemIds,
            CancellationToken cancellationToken = default)
    {
        if (externalItemIds.Count == 0)
            return [];

        return await _dbContext.ProductMappings
            .AsNoTracking()
            .Where(mapping =>
                mapping.StoreId == storeId &&
                mapping.Provider == provider &&
                externalItemIds.Contains(mapping.ExternalItemId))
            .ToListAsync(cancellationToken);
    }
}
