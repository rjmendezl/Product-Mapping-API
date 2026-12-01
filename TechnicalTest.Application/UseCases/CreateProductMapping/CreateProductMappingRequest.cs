using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Application.UseCases.CreateProductMapping;

public class CreateProductMappingRequest
{
    public required string StoreId { get; init; }

    public required DeliveryProvider Provider { get; init; }

    public required string ExternalItemId { get; init; }

    public required string PosProductId { get; init; }
}