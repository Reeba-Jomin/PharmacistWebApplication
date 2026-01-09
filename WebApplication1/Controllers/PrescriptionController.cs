using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class PrescriptionController : Controller
    {
        public IActionResult carted_med()
        {
            return View();
        }
        public IActionResult timer()
        {
            return View();
        }
        public IActionResult validation()
        {
            return View("validation");
        }
    }
}
