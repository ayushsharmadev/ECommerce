using System;
using System.Collections.Generic;
using System.Text;
using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiryTime { get; set; }

    public string? PasswordResetToken { get; set; }

    public DateTime? PasswordResetTokenExpiryUtc { get; set; }

    public string? PhoneNumber { get; set; }

    public string? AlternatePhoneNumber { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public string? ProfileImageUrl { get; set; }

    public ICollection<UserAddress> Addresses {get; set; } = new List<UserAddress>();

    public ICollection<WishlistItem>  WishlistItems{ get; set;  } = new List<WishlistItem>();

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public long? LanguageId { get; set; }

    public Language? Language { get; set; }

    public long? CurrencyId { get; set; }

    public Currency? Currency { get; set; }

}

