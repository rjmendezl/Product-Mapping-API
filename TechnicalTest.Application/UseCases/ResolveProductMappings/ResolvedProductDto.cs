namespace TechnicalTest.Application.UseCases.ResolveProductMappings;

public class ResolvedProductDto
{
    public required string ExternalItemId { get; init; }

    public required string PosProductId { get; init; }

    public required string Name { get; init; }

    public required decimal Price { get; init; }
}