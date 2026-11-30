namespace TechnicalTest.API.Contracts.Responses;

/*
This represents the common structure for every API error:
    {
    "errorCode": "DUPLICATE_MAPPING",
    "message": "A mapping already exists for this store, provider, and external item."
    }
*/
public class ErrorResponse
{
    public required string ErrorCode { get; init; }
    public required string Message { get; init; }
}