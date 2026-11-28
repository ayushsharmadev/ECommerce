namespace ECommerce.Web.ViewModels.Address;

public class UserAddressViewModel
{
    public long Id { get; set; }

    public string AddressType { get; set; }
        = string.Empty;

    public string FullName { get; set; }
        = string.Empty;

    public string PhoneNumber { get; set; }
        = string.Empty;

    public string AddressLine1 { get; set; }
        = string.Empty;

    public string AddressLine2 { get; set; }
        = string.Empty;

    public string City { get; set; }
        = string.Empty;

    public string State { get; set; }
        = string.Empty;

    public string Country { get; set; }
        = string.Empty;

    public string PostalCode { get; set; }
        = string.Empty;

    public bool IsDefault { get; set; }
}