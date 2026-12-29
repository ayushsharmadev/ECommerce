using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Authentication;

public sealed class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}