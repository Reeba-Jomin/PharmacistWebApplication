using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

public class PharmacistController : Controller
{
    private readonly ApplicationDbContext _context;

    public PharmacistController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Create([FromBody] Pharmacist pharmacist)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        _context.Pharmacists.Add(pharmacist);
        _context.SaveChanges();

        return Json(new { success = true });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Json(_context.Pharmacists.ToList());
    }
}