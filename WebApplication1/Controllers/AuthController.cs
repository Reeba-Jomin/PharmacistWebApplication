using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult LoginAndSignup()
        {
            return View();
        }

        // LOGIN
        [HttpPost]
        public IActionResult LoginAndSignup(string loginEmail, string loginPass)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.email == loginEmail && u.password == loginPass);
            var pharmacist = _context.Pharmacists
                .FirstOrDefault(u => u.email == loginEmail && u.password == loginPass);

            if (user != null)
            {
                if (user.role == "Admin")
                    return RedirectToAction("admin", "Home");

                
                HttpContext.Session.SetString("Username", user.name);
                return RedirectToAction("Index", "Home");
            }
            if (pharmacist != null)
            {
                if (pharmacist.role == "Pharmacist")
                    return RedirectToAction("PharmacistDashboard", "Home");
            }
            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // SIGNUP
        [HttpPost]
        public IActionResult Signup(string signupName, string signupEmail, string signupPass, string
            signupPhone, string signupAddress, string status)
        {
            if (_context.Users.Any(u => u.email == signupEmail))
            {
                TempData["Error"] = "Email already exists";
                return RedirectToAction("LoginAndSignup");
            }

            User user = new User
            {
                name = signupName,
                email = signupEmail,
                password = signupPass,
                phone = signupPhone,
                address = signupAddress,
                status = status,// (hash later)
                role = "User"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["ShowLogin"] = true;
            TempData["Sucess"] = "Registration successful. Please login.";

            return RedirectToAction("LoginAndSignup");
        }

        public IActionResult Logout()
        {
            return RedirectToAction("LoginAndSignup", "Auth");
        }
    }
}
