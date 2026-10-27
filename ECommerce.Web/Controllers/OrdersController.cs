using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
