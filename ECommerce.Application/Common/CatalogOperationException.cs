namespace ECommerce.Application.Common;

public sealed class CatalogOperationException : Exception
{
    public string ErrorKey { get; }

    public CatalogOperationException(string errorKey) : base(errorKey)
    {
        ErrorKey = errorKey;
    }
}