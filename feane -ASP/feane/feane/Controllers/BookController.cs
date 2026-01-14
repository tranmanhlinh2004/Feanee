using feane.Models;
using feane.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

public class BookController : Controller
{
    private readonly FeaneContext _context;

    public BookController(FeaneContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Create(BookTableModel model)
    {
        if (!ModelState.IsValid)
            return BadRequest("Dữ liệu không hợp lệ!");

        var booking = new BookTable
        {
            YourName = model.YourName,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email,
            Quantity = model.Quantity,
            BookDate = DateOnly.FromDateTime(model.BookDate) // Fix: Convert DateTime to DateOnly
        };

        _context.BookTables.Add(booking);
        _context.SaveChanges();

        return Json(new { success = true });
    }
}
