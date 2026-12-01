
namespace TechnicalTest.API.Contracts.Responses;

/*
This represents the response for a product mapping:
    {
        "id": 1,
        "storeId": "STORE-1",
        "provider": "UberEats",
        "externalItemId": "EXT-1",
        "posProductId": "POS-1",
        "createdAtUtc": "2023-01-01T00:00:00Z"
    }
*/

public class ProductMappingResponse
{
    public required int Id { get; init; }
    public required string StoreId { get; init; }
    public required string Provider { get; init; }
    public required string ExternalItemId { get; init; }
    public required string PosProductId { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
