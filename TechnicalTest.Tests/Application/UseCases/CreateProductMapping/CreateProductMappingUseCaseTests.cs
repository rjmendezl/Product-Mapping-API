
using Moq;
using TechnicalTest.Application.Exceptions;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Application.UseCases.CreateProductMapping;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Tests.Application.UseCases.CreateProductMapping;

public class CreateProductMappingUseCaseTests
{
    private readonly Mock<IProductMappingRepository> _mappingRepository;
    private readonly Mock<IPosProductRepository> _posProductRepository;
    private readonly CreateProductMappingUseCase _useCase;

    public CreateProductMappingUseCaseTests()
    {
        _mappingRepository = new Mock<IProductMappingRepository>();
        _posProductRepository = new Mock<IPosProductRepository>();

        _useCase = new CreateProductMappingUseCase(
            _mappingRepository.Object,
            _posProductRepository.Object);
    }

    // An active POS product allows mapping creation
    [Fact]
    public async Task ExecuteAsync_WithValidData_CreatesMapping()
    {
        // Arrange
        var request = new CreateProductMappingRequest
        {
            StoreId = "STORE-1",
            Provider = TechnicalTest.Domain.Enums.DeliveryProvider.UberEats,
            ExternalItemId = "UE-100",
            PosProductId = "P-100"
        };

        var product = new PosProduct(
            "P-100",
            "Hamburguesa clásica",
            6.50m,
            true);

        _posProductRepository
            .Setup(repository => repository.GetByIdAsync(
                "P-100",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mappingRepository
            .Setup(repository => repository.TryAddAsync(
                It.IsAny<ProductMapping>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("STORE-1", result.StoreId);
        Assert.Equal("UE-100", result.ExternalItemId);
        Assert.Equal("P-100", result.PosProductId);

        _mappingRepository.Verify(
            repository => repository.TryAddAsync(
                It.IsAny<ProductMapping>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 	Rule 4: The application correctly translates repository rejection into a duplicate exception
    [Fact]
    public async Task ExecuteAsync_WhenMappingAlreadyExists_ThrowsDuplicateProductMappingException()
    {
        // Arrange
        var request = new CreateProductMappingRequest
        {
            StoreId = "STORE-1",
            Provider = TechnicalTest.Domain.Enums.DeliveryProvider.UberEats,
            ExternalItemId = "UE-100",
            PosProductId = "P-100"
        };

        var product = new PosProduct(
            "P-100",
            "Hamburguesa clásica",
            6.50m,
            true);

        _posProductRepository
            .Setup(repository => repository.GetByIdAsync(
                "P-100",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mappingRepository
            .Setup(repository => repository.TryAddAsync(
                It.IsAny<ProductMapping>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateProductMappingException>(
            () => _useCase.ExecuteAsync(request));
    }

    // Rule 5: A mapping cannot reference a nonexistent product
    [Fact]
    public async Task ExecuteAsync_WithNonexistentPosProduct_ThrowsPosProductNotFoundException()
    {
        // Arrange
        var request = new CreateProductMappingRequest
        {
            StoreId = "STORE-1",
            Provider = TechnicalTest.Domain.Enums.DeliveryProvider.UberEats,
            ExternalItemId = "UE-100",
            PosProductId = "P-999"
        };

        _posProductRepository
            .Setup(repository => repository.GetByIdAsync(
                "P-999",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PosProduct?)null);

        // Act & Assert
        await Assert.ThrowsAsync<PosProductNotFoundException>(
            () => _useCase.ExecuteAsync(request));

        _mappingRepository.Verify(
            repository => repository.TryAddAsync(
                It.IsAny<ProductMapping>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // Rule 5: A new mapping cannot reference an inactive product
    [Fact]
    public async Task ExecuteAsync_WithInactivePosProduct_ThrowsPosProductInactiveException()
    {
        // Arrange
        var request = new CreateProductMappingRequest
        {
            StoreId = "STORE-1",
            Provider = TechnicalTest.Domain.Enums.DeliveryProvider.UberEats,
            ExternalItemId = "UE-100",
            PosProductId = "P-104"
        };

        var inactiveProduct = new PosProduct(
            "P-104",
            "Ensalada de temporada",
            5.25m,
            false);

        _posProductRepository
            .Setup(repository => repository.GetByIdAsync(
                "P-104",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(inactiveProduct);

        // Act & Assert
        await Assert.ThrowsAsync<PosProductInactiveException>(
            () => _useCase.ExecuteAsync(request));

        _mappingRepository.Verify(
            repository => repository.TryAddAsync(
                It.IsAny<ProductMapping>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
