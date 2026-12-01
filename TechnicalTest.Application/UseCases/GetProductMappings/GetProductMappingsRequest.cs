using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Application.UseCases.GetProductMappings;

public class GetProductMappingsRequest
{
    public string? StoreId { get; init; }

    public DeliveryProvider? Provider { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 20;
}