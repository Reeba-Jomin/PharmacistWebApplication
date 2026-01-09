using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult payment()
        {
            return View();
        }
        public IActionResult admin_payment()
        {
            return View();
        }
    }
}
