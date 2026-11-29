using TechnicalTest.Application.Exceptions;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.UseCases.CreateProductMapping;

public class CreateProductMappingUseCase
{
    private readonly IProductMappingRepository _mappingRepository;
    private readonly IPosProductRepository _posProductRepository;

    public CreateProductMappingUseCase(
        IProductMappingRepository mappingRepository,
        IPosProductRepository posProductRepository)
    {
        _mappingRepository = mappingRepository;
        _posProductRepository = posProductRepository;
    }

    // Execute the use case
    public async Task<ProductMapping> ExecuteAsync(
        CreateProductMappingRequest request,
        CancellationToken cancellationToken = default)
    {
        var mapping = new ProductMapping(
            request.StoreId,
            request.Provider,
            request.ExternalItemId,
            request.PosProductId,
            DateTime.UtcNow);

        // Check if the POS product exists and is active
        var posProduct = await _posProductRepository.GetByIdAsync(
            request.PosProductId,
            cancellationToken);

        // If the POS product does not exist, throw an exception
        if (posProduct is null)
        {
            throw new PosProductNotFoundException(request.PosProductId);
        }

        // If the POS product is inactive, throw an exception
        if (!posProduct.IsActive)
        {
            throw new PosProductInactiveException(request.PosProductId);
        }

        // Try to add the new product mapping to the repository
        var created = await _mappingRepository.TryAddAsync(
            mapping,
            cancellationToken);

        // If the mapping was not created (i.e., it already exists), throw a duplicate exception
        if (!created)
        {
            throw new DuplicateProductMappingException();
        }

        return mapping;
    }
}