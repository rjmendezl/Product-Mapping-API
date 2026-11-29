namespace TechnicalTest.Application.Exceptions;

public class PosProductInactiveException : Exception
{
    public PosProductInactiveException(string productId)
        : base($"POS product '{productId}' is inactive.")
    {
    }
}