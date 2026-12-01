using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Application.UseCases.ResolveProductMappings;

public class ResolveProductMappingsRequest
{
    public required string StoreId { get; init; }

    public required DeliveryProvider Provider { get; init; }

    public required IReadOnlyCollection<string> ExternalItemIds { get; init; }
}