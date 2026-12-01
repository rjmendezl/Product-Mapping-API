
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TechnicalTest.Domain.Enums;
using TechnicalTest.Infrastructure.Persistence;
using Xunit;

namespace TechnicalTest.Tests.Integration;

public class ProductMappingApiTests
    : IClassFixture<ProductMappingApiFactory>
{
    private readonly HttpClient _client;
    private readonly ProductMappingApiFactory _factory;

    public ProductMappingApiTests(ProductMappingApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateMapping_WithValidRequest_ReturnsCreatedAndPersistsMapping()
    {
        // Arrange
        var request = new
        {
            storeId = "STORE-INT-1",
            provider = "UberEats",
            externalItemId = "UE-INT-100",
            posProductId = "P-100"
        };

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1/product-mappings",
            request);

        // Assert - HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        // Assert - database persistence
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var persistedMapping = await dbContext.ProductMappings
            .SingleOrDefaultAsync(mapping =>
                mapping.StoreId == request.storeId &&
                mapping.Provider == DeliveryProvider.UberEats &&
                mapping.ExternalItemId == request.externalItemId);

        Assert.NotNull(persistedMapping);
        Assert.Equal(request.posProductId, persistedMapping.PosProductId);
    }
}
