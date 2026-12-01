using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TechnicalTest.Infrastructure.Persistence;
using Xunit;

namespace TechnicalTest.Tests.Integration;

public class ConcurrentProductMappingApiTests
    : IClassFixture<ConcurrentProductMappingApiFactory>
{
    private readonly HttpClient _client;
    private readonly ConcurrentProductMappingApiFactory _factory;

    public ConcurrentProductMappingApiTests(
        ConcurrentProductMappingApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateMapping_WithConcurrentDuplicateRequests_CreatesOnlyOneMapping()
    {
        // Arrange
        var request = new
        {
            storeId = "STORE-CONCURRENT-1",
            provider = "UberEats",
            externalItemId = "UE-CONCURRENT-100",
            posProductId = "P-100"
        };

        // Act
        var firstRequest = _client.PostAsJsonAsync(
            "/api/v1/product-mappings",
            request);

        var secondRequest = _client.PostAsJsonAsync(
            "/api/v1/product-mappings",
            request);

        var responses = await Task.WhenAll(firstRequest, secondRequest);

        // Assert - exactly one request succeeds
        Assert.Single(
            responses,
            response => response.StatusCode == HttpStatusCode.Created);

        // The other request must receive a conflict
        Assert.Single(
            responses,
            response => response.StatusCode == HttpStatusCode.Conflict);

        // Assert - only one mapping was persisted
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var mappingCount = await dbContext.ProductMappings
            .CountAsync(mapping =>
                mapping.StoreId == request.storeId &&
                mapping.ExternalItemId == request.externalItemId);

        Assert.Equal(1, mappingCount);
    }
}