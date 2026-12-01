using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Domain.Entities;

public class ProductMapping
{
    // EF Core uses this constructor when materializing entities.
    private ProductMapping()
    {
        StoreId = null!;
        ExternalItemId = null!;
        PosProductId = null!;
    }

    // Public constructor for creating a new ProductMapping instance.
    public ProductMapping(
        string storeId,
        DeliveryProvider provider,
        string externalItemId,
        string posProductId,
        DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(storeId))
            throw new ArgumentException("Store ID is required.", nameof(storeId));

        if (storeId.Length > 100)
            throw new ArgumentException(
                "Store ID cannot exceed 100 characters.",
                nameof(storeId));

        if (!Enum.IsDefined(provider))
            throw new ArgumentException("Invalid delivery provider.", nameof(provider));

        if (string.IsNullOrWhiteSpace(externalItemId))
            throw new ArgumentException("External item ID is required.", nameof(externalItemId));

        if (externalItemId.Length > 100)
            throw new ArgumentException(
                "External item ID cannot exceed 100 characters.",
                nameof(externalItemId));

        if (string.IsNullOrWhiteSpace(posProductId))
            throw new ArgumentException("POS product ID is required.", nameof(posProductId));

        if (createdAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Creation date must be in UTC.", nameof(createdAtUtc));

        StoreId = storeId;
        Provider = provider;
        ExternalItemId = externalItemId;
        PosProductId = posProductId;
        CreatedAtUtc = createdAtUtc;
    }

    // Properties with private setters to ensure encapsulation and control over state changes.
    public int Id { get; private set; }

    public string StoreId { get; private set; }

    public DeliveryProvider Provider { get; private set; }

    public string ExternalItemId { get; private set; }

    public string PosProductId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
}