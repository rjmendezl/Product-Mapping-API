namespace TechnicalTest.Application.UseCases.ResolveProductMappings;

public class ResolveProductMappingsResult
{
    public required IReadOnlyList<ResolvedProductDto> Resolved { get; init; }

    public required IReadOnlyList<MissingProductDto> Missing { get; init; }
}