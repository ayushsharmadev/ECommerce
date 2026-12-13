namespace ECommerce.Web.ViewModels.Admin;

public class AdminUserViewModel
{
    public long Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public int AddressCount { get; set; }

    public int OrderCount { get; set; }

    public bool IsActive { get; set; }

    public bool IsAdmin { get; set; }
}