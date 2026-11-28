using ECommerce.Web.ViewModels.Product;
using ECommerce.Web.ViewModels.Category;

namespace ECommerce.Web.ViewModels.Home;

public class HomeViewModel
{
    public List<ProductViewModel> FeaturedProducts { get; set; } = [];

    public List<CategoryViewModel> FeaturedCategories { get; set; } = [];
}