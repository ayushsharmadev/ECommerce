namespace ECommerce.Application.Common;

public sealed class ProductOperationException : Exception
{
    public string ErrorKey { get; }

    public ProductOperationException(string errorKey) : base(errorKey)
    {
        ErrorKey = errorKey;
    }
}