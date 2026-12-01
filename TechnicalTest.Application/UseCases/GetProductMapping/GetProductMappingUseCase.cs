using TechnicalTest.Application.Exceptions;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.UseCases.GetProductMapping;

public class GetProductMappingUseCase
{
    private readonly IProductMappingRepository _mappingRepository;

    public GetProductMappingUseCase(
        IProductMappingRepository mappingRepository)
    {
        _mappingRepository = mappingRepository;
    }

    // Execute the use case
    public async Task<ProductMapping> ExecuteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var mapping = await _mappingRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (mapping is null)
        {
            // If the mapping was not found, throw a MappingNotFoundException
            throw new MappingNotFoundException(id);
        }

        return mapping;
    }
}