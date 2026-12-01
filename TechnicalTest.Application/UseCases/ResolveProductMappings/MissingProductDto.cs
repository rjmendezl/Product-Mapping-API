namespace TechnicalTest.Application.UseCases.ResolveProductMappings;

public class MissingProductDto
{
    public required string ExternalItemId { get; init; }

    public required string Reason { get; init; }
}