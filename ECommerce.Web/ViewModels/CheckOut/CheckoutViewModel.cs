using ECommerce.Web.ViewModels.Address;

namespace ECommerce.Web.ViewModels.CheckOut
{
    public class CheckoutViewModel
    {
        public decimal TotalAmount { get; set; }

        public List<UserAddressViewModel>
            Addresses
        { get; set; }
            = [];

        public long SelectedAddressId { get; set; }
    }
}
