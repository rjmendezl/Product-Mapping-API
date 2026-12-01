
namespace TechnicalTest.API.Contracts.Responses;

/*
This represents the paginated response:
    {
    "items": [],
    "total": 0
    }
*/
public class ProductMappingListResponse
{
    public required IReadOnlyList<ProductMappingResponse> Items { get; init; }
    public required int Total { get; init; }
}
