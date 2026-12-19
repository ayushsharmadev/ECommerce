using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Infrastructure.Payments;

public static class RazorpaySignatureVerifier
{
    public static bool VerifyPayment(string orderId, string paymentId, string signature, string secret)
    {
        if (string.IsNullOrWhiteSpace(orderId) || string.IsNullOrWhiteSpace(paymentId) || string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(secret))
            return false;

        return Verify(Encoding.UTF8.GetBytes($"{orderId}|{paymentId}"), signature, secret);
    }

    public static bool VerifyWebhook(byte[] body, string signature, string secret)
    {
        if (body.Length == 0 || string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(secret))
            return false;

        return Verify(body, signature, secret);
    }

    private static bool Verify(byte[] payload, string signature, string secret)
    {
        Span<byte> supplied = stackalloc byte[32];

        if (string.IsNullOrWhiteSpace(signature))
            return false;

        var trimmed = signature.AsSpan().Trim();
        if (trimmed.Length != 64) // 32 bytes = 64 hex characters
            return false;

        try
        {
            Convert.FromHexString(trimmed).CopyTo(supplied);
        }
        catch (FormatException)
        {
            return false;
        }

        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), payload);

        return CryptographicOperations.FixedTimeEquals(expected, supplied);
    }
}