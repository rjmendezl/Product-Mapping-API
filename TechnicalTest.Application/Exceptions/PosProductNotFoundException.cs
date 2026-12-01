namespace TechnicalTest.Application.Exceptions;

public class PosProductNotFoundException : Exception
{
    public PosProductNotFoundException(string productId)
        : base($"POS product '{productId}' was not found.")
    {
    }
}