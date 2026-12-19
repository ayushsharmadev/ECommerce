using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Payments;

public sealed class VerifyGatewayPaymentDto
{
    [Required]
    public string GatewayOrderId { get; set; } = string.Empty;

    [Required]
    public string GatewayPaymentId { get; set; } = string.Empty;

    [Required]
    public string Signature { get; set; } = string.Empty;
}