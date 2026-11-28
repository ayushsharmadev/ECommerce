namespace ECommerce.Web.Models.Requests;

public class UpdateCartRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}