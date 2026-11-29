using TechnicalTest.Domain.Entities;
using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Application.Interfaces;

public interface IProductMappingRepository
{
    // Attempts to create a mapping. Returns false if a duplicate already exists.
    Task<bool> TryAddAsync(
        ProductMapping mapping,
        CancellationToken cancellationToken = default);

    // Retrieves one mapping by its ID.
    Task<ProductMapping?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    // Retrieves mappings with optional filters and pagination.
    Task<(IReadOnlyList<ProductMapping> Items, int Total)> GetPagedAsync(
        string? storeId,
        DeliveryProvider? provider,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    // Retrieves mappings matching a list of external item IDs for the resolve endpoint.
    Task<IReadOnlyList<ProductMapping>> GetByExternalItemIdsAsync(
        string storeId,
        DeliveryProvider provider,
        IReadOnlyCollection<string> externalItemIds,
        CancellationToken cancellationToken = default);
}