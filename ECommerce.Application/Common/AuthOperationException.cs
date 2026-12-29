namespace ECommerce.Application.Common;

public sealed class AuthOperationException : Exception
{
    public string ErrorKey { get; }

    public AuthOperationException(string errorKey) : base(errorKey)
    {
        ErrorKey = errorKey;
    }
}