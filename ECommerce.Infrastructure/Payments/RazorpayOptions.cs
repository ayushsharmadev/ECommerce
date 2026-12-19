using System.ComponentModel.DataAnnotations;

namespace ECommerce.Infrastructure.Payments;

public sealed class RazorpayOptions
{
    public const string SectionName = "Razorpay";

    [Required]
    public string KeyId { get; set; } = string.Empty;

    [Required]
    public string KeySecret { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;

    [Required]
    public string Currency { get; set; } = "INR";
}