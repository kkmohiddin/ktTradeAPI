using Microsoft.AspNetCore.Mvc;

namespace KtTrading.Controllers
{
    public class SaleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
