
using System.ComponentModel.DataAnnotations;

namespace TechnicalTest.API.Contracts.Requests;

// example: GET /api/v1/product-mappings?storeId=STORE-1&provider=UberEats&page=1&pageSize=20
public class GetProductMappingsRequest
{
    [StringLength(100)]
    public string? StoreId { get; init; }

    [RegularExpression("^(UberEats|DoorDash|Grubhub)$")]
    public string? Provider { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
