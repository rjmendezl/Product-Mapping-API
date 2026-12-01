
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Persistence;

namespace TechnicalTest.Infrastructure.Repositories;

public class PosProductRepository : IPosProductRepository
{
    // Receives the EF Core DbContext through dependency injection
    private readonly AppDbContext _dbContext;

    public PosProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Gets a product by its ID from the database asynchronously.
    public async Task<PosProduct?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.PosProducts
            .AsNoTracking() // only retrieve data, no modifying it
            .FirstOrDefaultAsync( // returns the first product that matches the condition or null if none found
                product => product.Id == id,
                cancellationToken);
    }

    // Gets a list of products by their IDs from the database asynchronously.
    public async Task<IReadOnlyList<PosProduct>> GetByIdsAsync(
        IReadOnlyCollection<string> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return [];

        return await _dbContext.PosProducts
            .AsNoTracking() // only retrieve data, no modifying it
            .Where(product => ids.Contains(product.Id)) // filters products whose IDs are in the provided list
            .ToListAsync(cancellationToken);
    }
}
