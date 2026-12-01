
using Moq;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Application.UseCases.ResolveProductMappings;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Tests.Application.UseCases.ResolveProductMappings;

public class ResolveProductMappingsUseCaseTests
{
    private readonly Mock<IProductMappingRepository> _mappingRepository;
    private readonly Mock<IPosProductRepository> _posProductRepository;
    private readonly ResolveProductMappingsUseCase _useCase;

    // All IDs map to active POS products.
    public ResolveProductMappingsUseCaseTests()
    {
        _mappingRepository = new Mock<IProductMappingRepository>();
        _posProductRepository = new Mock<IPosProductRepository>();

        _useCase = new ResolveProductMappingsUseCase(
            _mappingRepository.Object,
            _posProductRepository.Object);
    }

    // Mapped and unmapped IDs are separated correctly.
    [Fact]
    public async Task ExecuteAsync_WhenAllProductsAreMapped_ReturnsAllAsResolved()
    {
        // Arrange
        var request = CreateRequest("UE-100", "UE-101");

        var mappings = new[]
        {
            CreateMapping("UE-100", "P-100"),
            CreateMapping("UE-101", "P-101")
        };

        var products = new[]
        {
            new PosProduct("P-100", "Hamburguesa clásica", 6.50m, true),
            new PosProduct("P-101", "Papas medianas", 2.75m, true)
        };

        SetupRepositories(mappings, products);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(2, result.Resolved.Count);
        Assert.Empty(result.Missing);

        Assert.Equal("UE-100", result.Resolved[0].ExternalItemId);
        Assert.Equal("P-100", result.Resolved[0].PosProductId);
        Assert.Equal("Hamburguesa clásica", result.Resolved[0].Name);
        Assert.Equal(6.50m, result.Resolved[0].Price);

        Assert.Equal("UE-101", result.Resolved[1].ExternalItemId);
        Assert.Equal("P-101", result.Resolved[1].PosProductId);
    }

    // Historical mappings to inactive products are reported as missing.
    [Fact]
    public async Task ExecuteAsync_WhenSomeProductsAreNotMapped_SeparatesResolvedAndMissing()
    {
        // Arrange
        var request = CreateRequest("UE-100", "UE-UNKNOWN");

        var mappings = new[]
        {
            CreateMapping("UE-100", "P-100")
        };

        var products = new[]
        {
            new PosProduct("P-100", "Hamburguesa clásica", 6.50m, true)
        };

        SetupRepositories(mappings, products);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Single(result.Resolved);
        Assert.Single(result.Missing);

        Assert.Equal("UE-100", result.Resolved[0].ExternalItemId);

        Assert.Equal("UE-UNKNOWN", result.Missing[0].ExternalItemId);
        Assert.Equal("NOT_MAPPED", result.Missing[0].Reason);
    }

    // Duplicate input IDs and their original order are preserved.
    [Fact]
    public async Task ExecuteAsync_WhenMappedProductIsInactive_ReturnsItAsMissing()
    {
        // Arrange
        var request = CreateRequest("UE-OLD-9");

        var mappings = new[]
        {
            CreateMapping("UE-OLD-9", "P-104")
        };

        var products = new[]
        {
            new PosProduct(
                "P-104",
                "Ensalada de temporada",
                5.25m,
                false)
        };

        SetupRepositories(mappings, products);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Empty(result.Resolved);
        Assert.Single(result.Missing);

        Assert.Equal("UE-OLD-9", result.Missing[0].ExternalItemId);
        Assert.Equal("POS_PRODUCT_INACTIVE", result.Missing[0].Reason);
    }

    [Fact]
    public async Task ExecuteAsync_WhenInputContainsDuplicateIds_PreservesOrderAndDuplicates()
    {
        // Arrange
        var request = CreateRequest("UE-100", "UE-101", "UE-100");

        var mappings = new[]
        {
            CreateMapping("UE-100", "P-100"),
            CreateMapping("UE-101", "P-101")
        };

        var products = new[]
        {
            new PosProduct("P-100", "Hamburguesa clásica", 6.50m, true),
            new PosProduct("P-101", "Papas medianas", 2.75m, true)
        };

        SetupRepositories(mappings, products);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.Equal(3, result.Resolved.Count);
        Assert.Equal(
            new[] { "UE-100", "UE-101", "UE-100" },
            result.Resolved.Select(item => item.ExternalItemId));
    }

    private static ResolveProductMappingsRequest CreateRequest(
        params string[] externalItemIds)
    {
        return new ResolveProductMappingsRequest
        {
            StoreId = "STORE-1",
            Provider = DeliveryProvider.UberEats,
            ExternalItemIds = externalItemIds
        };
    }

    private static ProductMapping CreateMapping(
        string externalItemId,
        string posProductId)
    {
        return new ProductMapping(
            "STORE-1",
            DeliveryProvider.UberEats,
            externalItemId,
            posProductId,
            DateTime.UtcNow);
    }

    private void SetupRepositories(
        IReadOnlyList<ProductMapping> mappings,
        IReadOnlyList<PosProduct> products)
    {
        _mappingRepository
            .Setup(repository => repository.GetByExternalItemIdsAsync(
                "STORE-1",
                DeliveryProvider.UberEats,
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(mappings);

        _posProductRepository
            .Setup(repository => repository.GetByIdsAsync(
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);
    }
}
