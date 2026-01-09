using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class SupportController : Controller
    {
        public IActionResult support()
        {
            return View();
        }
        public IActionResult ticket()
        {
            return View();
        }
    }
}
