
using System.ComponentModel.DataAnnotations;

namespace TechnicalTest.API.Contracts.Requests;

public class ResolveProductMappingsRequest
{
    [Required]
    [StringLength(100)]
    public string? StoreId { get; init; }

    [Required]
    [RegularExpression("^(UberEats|DoorDash|Grubhub)$")]
    public string? Provider { get; init; }

    [Required]
    [MinLength(1)]
    public List<string>? ExternalItemIds { get; init; }
}
