using TechnicalTest.Application.Interfaces;

namespace TechnicalTest.Application.UseCases.GetProductMappings;

public class GetProductMappingsUseCase
{
    private readonly IProductMappingRepository _mappingRepository;

    public GetProductMappingsUseCase(
        IProductMappingRepository mappingRepository)
    {
        _mappingRepository = mappingRepository;
    }

    public async Task<GetProductMappingsResult> ExecuteAsync(
        GetProductMappingsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Page < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.Page),
                "Page must be greater than zero.");
        }

        if (request.PageSize < 1 || request.PageSize > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.PageSize),
                "Page size must be between 1 and 100.");
        }

        var (items, total) = await _mappingRepository.GetPagedAsync(
            request.StoreId,
            request.Provider,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new GetProductMappingsResult
        {
            Items = items,
            Total = total
        };
    }
}