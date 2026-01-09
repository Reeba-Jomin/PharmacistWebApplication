using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    
    public class MedicineController : Controller
    {
        
        public IActionResult my_order()
        {
            return View();
        }
        public IActionResult medicine_update()
        {
            return View();
        }
    
        private readonly ApplicationDbContext _context;
        public MedicineController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost("Create")]
        public IActionResult Create([FromBody] Medicine medicine)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                _context.Medicines.Add(medicine);
                _context.SaveChanges();

                return Ok();
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
