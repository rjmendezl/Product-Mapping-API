
namespace TechnicalTest.API.Contracts.Responses;

/*
This represents the response for resolving product mappings:
    {
        "resolved": [
            {
                "externalItemId": "EXT-1",
                "posProductId": "POS-1",
                "name": "Product 1",
                "price": 10.99
            }
        ],
        "missing": [
            {
                "externalItemId": "EXT-2",
                "reason": "Not found in POS"
            }
        ]
    }
*/

public class ResolveProductMappingsResponse
{
    public required IReadOnlyList<ResolvedProductResponse> Resolved { get; init; }
    public required IReadOnlyList<MissingProductResponse> Missing { get; init; }
}

public class ResolvedProductResponse
{
    public required string ExternalItemId { get; init; }
    public required string PosProductId { get; init; }
    public required string Name { get; init; }
    public required decimal Price { get; init; }
}

public class MissingProductResponse
{
    public required string ExternalItemId { get; init; }
    public required string Reason { get; init; }
}
