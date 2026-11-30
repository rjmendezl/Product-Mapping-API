using Microsoft.AspNetCore.Mvc;
using TechnicalTest.API.Contracts.Responses;
using TechnicalTest.Application.Exceptions;

namespace TechnicalTest.API.Middleware;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "An unhandled exception occurred while processing the request.");

            if (context.Response.HasStarted)
                throw;

            // Map the exception to an appropriate HTTP status code and error response.
            var (statusCode, errorCode, message) = exception switch
            {
                DuplicateProductMappingException =>
                    (409, "DUPLICATE_MAPPING", exception.Message),

                MappingNotFoundException =>
                    (404, "MAPPING_NOT_FOUND", exception.Message),

                PosProductNotFoundException =>
                    (422, "POS_PRODUCT_NOT_FOUND", exception.Message),

                PosProductInactiveException =>
                    (422, "POS_PRODUCT_INACTIVE", exception.Message),

                ArgumentException =>
                    (400, "VALIDATION_ERROR", exception.Message),

                _ =>
                    (500, "INTERNAL_SERVER_ERROR",
                        "An unexpected error occurred.")
            };

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            var response = new ErrorResponse
            {
                ErrorCode = errorCode,
                Message = message
            };

            await context.Response.WriteAsJsonAsync(
                response,
                context.RequestAborted);
        }
    }
}