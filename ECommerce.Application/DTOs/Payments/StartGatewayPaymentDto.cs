using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Payments;

public sealed class StartGatewayPaymentDto
{
    [Range(1, long.MaxValue)]
    public long AddressId { get; set; }

    [Required]
    public Guid CheckoutAttemptId { get; set; }
}
