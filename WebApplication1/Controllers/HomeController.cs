using Microsoft.AspNetCore.Hosting;                  
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext  context, ILogger<HomeController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;

        [HttpGet]
        public IActionResult Index()
        {
            var medicines = _context.Medicines.ToList();
            return View(medicines);
        }
        [HttpPost]
        public IActionResult Index(Medicine medicine)
        {
            if (ModelState.IsValid)
            {
                // 🔽 PASTE YOUR IMAGE CODE HERE
                if (medicine.ImageFile != null)
                {
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "images/medicines");
                    Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid() + Path.GetExtension(medicine.ImageFile.FileName);
                    string filePath = Path.Combine(folder, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    medicine.ImageFile.CopyTo(stream);

                    medicine.ImagePath = "/images/medicines/" + fileName;
                }

                // Save medicine to database
                _context.Medicines.Add(medicine);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            return View();
        }
        public IActionResult PharmacistDashboard()
        {
            return View();
        }
        public IActionResult admin()
        {
            return View();
        }

        public IActionResult pharmacist()
        {
            return View();
        }
        public IActionResult analytics()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
