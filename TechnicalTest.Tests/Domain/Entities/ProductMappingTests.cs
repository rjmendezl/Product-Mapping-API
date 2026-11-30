
using TechnicalTest.Domain.Entities;
using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Tests.Domain.Entities;

public class ProductMappingTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesProductMapping()
    {
        // Arrange
        var createdAtUtc = DateTime.UtcNow;

        // Act
        var mapping = new ProductMapping(
            "STORE-1",
            DeliveryProvider.UberEats,
            "UE-100",
            "P-100",
            createdAtUtc);

        // Assert
        Assert.Equal("STORE-1", mapping.StoreId);
        Assert.Equal(DeliveryProvider.UberEats, mapping.Provider);
        Assert.Equal("UE-100", mapping.ExternalItemId);
        Assert.Equal("P-100", mapping.PosProductId);
        Assert.Equal(createdAtUtc, mapping.CreatedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidStoreId_ThrowsArgumentException(
        string? storeId)
    {
        Assert.Throws<ArgumentException>(() =>
            new ProductMapping(
                storeId!,
                DeliveryProvider.UberEats,
                "UE-100",
                "P-100",
                DateTime.UtcNow));
    }

    [Fact]
    public void Constructor_WithStoreIdLongerThan100Characters_ThrowsArgumentException()
    {
        var storeId = new string('S', 101);

        Assert.Throws<ArgumentException>(() =>
            new ProductMapping(
                storeId,
                DeliveryProvider.UberEats,
                "UE-100",
                "P-100",
                DateTime.UtcNow));
    }

    [Fact]
    public void Constructor_WithExternalItemIdLongerThan100Characters_ThrowsArgumentException()
    {
        var externalItemId = new string('X', 101);

        Assert.Throws<ArgumentException>(() =>
            new ProductMapping(
                "STORE-1",
                DeliveryProvider.UberEats,
                externalItemId,
                "P-100",
                DateTime.UtcNow));
    }

    [Fact]
    public void Constructor_WithInvalidProvider_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new ProductMapping(
                "STORE-1",
                (DeliveryProvider)999,
                "UE-100",
                "P-100",
                DateTime.UtcNow));
    }

    [Fact]
    public void Constructor_WithNonUtcDateTime_ThrowsArgumentException()
    {
        var localDateTime = DateTime.SpecifyKind(
            DateTime.Now,
            DateTimeKind.Local);

        Assert.Throws<ArgumentException>(() =>
            new ProductMapping(
                "STORE-1",
                DeliveryProvider.UberEats,
                "UE-100",
                "P-100",
                localDateTime));
    }
}
