
using System.ComponentModel.DataAnnotations;

namespace TechnicalTest.API.Contracts.Requests;

public class CreateProductMappingRequest
{
    [Required]
    [StringLength(100)]
    public string? StoreId { get; init; }

    [Required]
    [RegularExpression("^(UberEats|DoorDash|Grubhub)$")]
    public string? Provider { get; init; }

    [Required]
    [StringLength(100)]
    public string? ExternalItemId { get; init; }

    [Required]
    [StringLength(50)]
    public string? PosProductId { get; init; }
}
