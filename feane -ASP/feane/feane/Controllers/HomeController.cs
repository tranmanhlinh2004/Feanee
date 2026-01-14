using feane.Models;
using feane.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace feane.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FeaneContext _context;

        // Inject DB + Logger
        public HomeController(ILogger<HomeController> logger, FeaneContext context)
        {
            _logger = logger;
            _context = context;
        }

        // ---- ONLY ONE INDEX() ----
        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await _context.ProductCategories
                .Where(x => x.IsActive)
                .OrderBy(x => x.Position)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
        [HttpPost]
public IActionResult BookTable(BookTableModel model)
{
    try
    {
        if (!ModelState.IsValid)
            return BadRequest("Dữ liệu không hợp lệ!");

        var booking = new BookTable
        {
            YourName = model.YourName,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email,
            Quantity = model.Quantity,
            BookDate = DateOnly.FromDateTime(model.BookDate)
        };

        _context.BookTables.Add(booking);
        _context.SaveChanges();

        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return StatusCode(500, ex.Message);
    }
}

    }
}
