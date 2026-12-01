
using Microsoft.AspNetCore.Mvc;
using TechnicalTest.API.Contracts.Requests;
using TechnicalTest.API.Contracts.Responses;
using TechnicalTest.Application.UseCases.CreateProductMapping;
using TechnicalTest.Application.UseCases.GetProductMapping;
using TechnicalTest.Application.UseCases.GetProductMappings;
using TechnicalTest.Application.UseCases.ResolveProductMappings;
using TechnicalTest.Domain.Enums;

// API use cases for handling product mapping operations.
using ApiCreateRequest = TechnicalTest.API.Contracts.Requests.CreateProductMappingRequest;
using ApiListRequest = TechnicalTest.API.Contracts.Requests.GetProductMappingsRequest;
using ApiResolveRequest = TechnicalTest.API.Contracts.Requests.ResolveProductMappingsRequest;

// Application use cases for handling product mapping operations.
using CreateRequest = TechnicalTest.Application.UseCases.CreateProductMapping.CreateProductMappingRequest;
using ListRequest = TechnicalTest.Application.UseCases.GetProductMappings.GetProductMappingsRequest;
using ResolveRequest = TechnicalTest.Application.UseCases.ResolveProductMappings.ResolveProductMappingsRequest;

namespace TechnicalTest.API.Controllers;

[ApiController]
[Route("api/v1/product-mappings")]
public class ProductMappingsController : ControllerBase
{
    private readonly CreateProductMappingUseCase _createUseCase;
    private readonly GetProductMappingUseCase _getUseCase;
    private readonly GetProductMappingsUseCase _listUseCase;
    private readonly ResolveProductMappingsUseCase _resolveUseCase;

    public ProductMappingsController(
        CreateProductMappingUseCase createUseCase,
        GetProductMappingUseCase getUseCase,
        GetProductMappingsUseCase listUseCase,
        ResolveProductMappingsUseCase resolveUseCase)
    {
        _createUseCase = createUseCase;
        _getUseCase = getUseCase;
        _listUseCase = listUseCase;
        _resolveUseCase = resolveUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductMappingResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductMappingResponse>> Create(
        [FromBody] ApiCreateRequest request,
        CancellationToken cancellationToken)
    {
        var applicationRequest = new CreateRequest
        {
            StoreId = request.StoreId!,
            Provider = ParseProvider(request.Provider!),
            ExternalItemId = request.ExternalItemId!,
            PosProductId = request.PosProductId!
        };

        var mapping = await _createUseCase.ExecuteAsync(
            applicationRequest,
            cancellationToken);

        var response = MapToResponse(mapping);

        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductMappingResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductMappingResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var mapping = await _getUseCase.ExecuteAsync(
            id,
            cancellationToken);

        return Ok(MapToResponse(mapping));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ProductMappingListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductMappingListResponse>> GetAll(
        [FromQuery] ApiListRequest request,
        CancellationToken cancellationToken)
    {
        var applicationRequest = new ListRequest
        {
            StoreId = request.StoreId,
            Provider = request.Provider is null
                ? null
                : ParseProvider(request.Provider),
            Page = request.Page,
            PageSize = request.PageSize
        };

        var result = await _listUseCase.ExecuteAsync(
            applicationRequest,
            cancellationToken);

        var response = new ProductMappingListResponse
        {
            Items = result.Items.Select(MapToResponse).ToList(),
            Total = result.Total
        };

        return Ok(response);
    }

    [HttpPost("resolve")]
    [ProducesResponseType(typeof(ResolveProductMappingsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResolveProductMappingsResponse>> Resolve(
        [FromBody] ApiResolveRequest request,
        CancellationToken cancellationToken)
    {
        var applicationRequest = new ResolveRequest
        {
            StoreId = request.StoreId!,
            Provider = ParseProvider(request.Provider!),
            ExternalItemIds = request.ExternalItemIds!
        };

        var result = await _resolveUseCase.ExecuteAsync(
            applicationRequest,
            cancellationToken);

        var response = new ResolveProductMappingsResponse
        {
            Resolved = result.Resolved
                .Select(item => new ResolvedProductResponse
                {
                    ExternalItemId = item.ExternalItemId,
                    PosProductId = item.PosProductId,
                    Name = item.Name,
                    Price = item.Price
                })
                .ToList(),

            Missing = result.Missing
                .Select(item => new MissingProductResponse
                {
                    ExternalItemId = item.ExternalItemId,
                    Reason = item.Reason
                })
                .ToList()
        };

        return Ok(response);
    }

    private static DeliveryProvider ParseProvider(string provider)
    {
        if (!Enum.TryParse<DeliveryProvider>(
                provider,
                ignoreCase: false,
                out var result) ||
            !Enum.IsDefined(result))
        {
            throw new ArgumentException("Invalid delivery provider.");
        }

        return result;
    }

    private static ProductMappingResponse MapToResponse(
        TechnicalTest.Domain.Entities.ProductMapping mapping)
    {
        return new ProductMappingResponse
        {
            Id = mapping.Id,
            StoreId = mapping.StoreId,
            Provider = mapping.Provider.ToString(),
            ExternalItemId = mapping.ExternalItemId,
            PosProductId = mapping.PosProductId,
            CreatedAtUtc = mapping.CreatedAtUtc
        };
    }
}
