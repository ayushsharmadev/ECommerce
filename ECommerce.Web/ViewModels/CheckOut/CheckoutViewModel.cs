using ECommerce.Web.ViewModels.Address;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels.CheckOut;

public sealed class CheckoutViewModel
{
    public decimal TotalAmount { get; set; }
    public List<UserAddressViewModel> Addresses { get; set; } = [];

    [Range(1, long.MaxValue)]
    public long SelectedAddressId { get; set; }

    [Required]
    public Guid CheckoutAttemptId { get; set; }
}
