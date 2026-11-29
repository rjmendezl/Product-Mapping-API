using TechnicalTest.Application.Interfaces;

namespace TechnicalTest.Application.UseCases.ResolveProductMappings;

public class ResolveProductMappingsUseCase
{
    private readonly IProductMappingRepository _mappingRepository;
    private readonly IPosProductRepository _posProductRepository;

    public ResolveProductMappingsUseCase(
        IProductMappingRepository mappingRepository,
        IPosProductRepository posProductRepository)
    {
        _mappingRepository = mappingRepository;
        _posProductRepository = posProductRepository;
    }

    public async Task<ResolveProductMappingsResult> ExecuteAsync(
        ResolveProductMappingsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.StoreId))
        {
            throw new ArgumentException("Store ID is required.");
        }

        if (request.ExternalItemIds is null || request.ExternalItemIds.Count == 0)
        {
            throw new ArgumentException("At least one external item ID is required.");
        }

        if (request.ExternalItemIds.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("External item IDs cannot be empty.");
        }

        // Retrieve the product mappings for the given store, provider, and external item IDs
        var mappings = await _mappingRepository.GetByExternalItemIdsAsync(
            request.StoreId,
            request.Provider,
            request.ExternalItemIds,
            cancellationToken);

        // Create a dictionary to quickly look up mappings by external item ID
        var mappingsByExternalId = mappings.ToDictionary(
            mapping => mapping.ExternalItemId);

        // Retrieve the POS products corresponding to the mappings
        var posProductIds = mappings
            .Select(mapping => mapping.PosProductId)
            .Distinct()
            .ToArray();

        // Retrieve the POS products from the repository
        var posProducts = await _posProductRepository.GetByIdsAsync(
            posProductIds,
            cancellationToken);

        // Create a dictionary to quickly look up POS products by their ID
        var posProductsById = posProducts.ToDictionary(
            product => product.Id);

        // Prepare lists to hold resolved and missing products
        var resolved = new List<ResolvedProductDto>();
        var missing = new List<MissingProductDto>();

        // Iterate through the requested external item IDs to determine their mapping status
        foreach (var externalItemId in request.ExternalItemIds)
        {
            // If there is no mapping for the external item ID, add it to the missing list
            if (!mappingsByExternalId.TryGetValue(
                externalItemId,
                out var mapping))
            {
                missing.Add(new MissingProductDto
                {
                    ExternalItemId = externalItemId,
                    Reason = "NOT_MAPPED"
                });

                continue;
            }

            if (!posProductsById.TryGetValue(
                mapping.PosProductId,
                out var posProduct))
            {
                // A mapping without a corresponding POS product should
                // not normally be possible because of the database FK.
                throw new InvalidOperationException(
                    $"POS product '{mapping.PosProductId}' referenced by mapping '{mapping.Id}' was not found.");
            }

            // If the POS product is inactive, add it to the missing list
            if (!posProduct.IsActive)
            {
                missing.Add(new MissingProductDto
                {
                    ExternalItemId = externalItemId,
                    Reason = "POS_PRODUCT_INACTIVE"
                });

                continue;
            }

            // If the mapping and POS product are valid, add it to the resolved list
            resolved.Add(new ResolvedProductDto
            {
                ExternalItemId = externalItemId,
                PosProductId = posProduct.Id,
                Name = posProduct.Name,
                Price = posProduct.Price
            });
        }

        return new ResolveProductMappingsResult
        {
            Resolved = resolved,
            Missing = missing
        };
    }
}