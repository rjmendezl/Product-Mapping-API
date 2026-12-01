
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Tests.Domain.Entities;

public class PosProductTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesPosProduct()
    {
        // Arrange & Act
        var product = new PosProduct(
            "P-100",
            "Hamburguesa clásica",
            6.50m,
            true);

        // Assert
        Assert.Equal("P-100", product.Id);
        Assert.Equal("Hamburguesa clásica", product.Name);
        Assert.Equal(6.50m, product.Price);
        Assert.True(product.IsActive);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidId_ThrowsArgumentException(
        string? id)
    {
        Assert.Throws<ArgumentException>(() =>
            new PosProduct(id!, "Product", 5.00m, true));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidName_ThrowsArgumentException(
        string? name)
    {
        Assert.Throws<ArgumentException>(() =>
            new PosProduct("P-100", name!, 5.00m, true));
    }

    [Fact]
    public void Constructor_WithNegativePrice_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new PosProduct("P-100", "Product", -1.00m, true));
    }

    [Fact]
    public void Deactivate_WhenProductIsActive_SetsIsActiveToFalse()
    {
        // Arrange
        var product = new PosProduct(
            "P-100",
            "Hamburguesa clásica",
            6.50m,
            true);

        // Act
        product.Deactivate();

        // Assert
        Assert.False(product.IsActive);
    }

    [Fact]
    public void Activate_WhenProductIsInactive_SetsIsActiveToTrue()
    {
        // Arrange
        var product = new PosProduct(
            "P-104",
            "Ensalada de temporada",
            5.25m,
            false);

        // Act
        product.Activate();

        // Assert
        Assert.True(product.IsActive);
    }
}
