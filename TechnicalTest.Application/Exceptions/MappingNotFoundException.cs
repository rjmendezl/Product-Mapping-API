namespace TechnicalTest.Application.Exceptions;

public class MappingNotFoundException : Exception
{
    public MappingNotFoundException(int mappingId)
        : base($"Product mapping '{mappingId}' was not found.")
    {
    }
}