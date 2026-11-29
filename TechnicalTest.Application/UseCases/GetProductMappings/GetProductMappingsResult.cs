using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.UseCases.GetProductMappings;

public class GetProductMappingsResult
{
    public required IReadOnlyList<ProductMapping> Items { get; init; }

    public required int Total { get; init; }
}