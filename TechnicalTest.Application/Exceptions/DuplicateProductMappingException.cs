namespace TechnicalTest.Application.Exceptions;

public class DuplicateProductMappingException : Exception
{
    public DuplicateProductMappingException()
        : base("A mapping already exists for this store, provider, and external item ID.")
    {
    }
}