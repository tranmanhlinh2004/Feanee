using feane.Models;
using feane.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class MenuController : Controller
{
    private readonly FeaneContext _context;
    public MenuController(FeaneContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new MenuViewModel
        {
            Products = await _context.Products
                         .Include(x => x.Category)
                         .OrderByDescending(x => x.ProductId)
                         .ToListAsync(),

            Categories = await _context.ProductCategories
                         .Where(x => x.IsActive)
                         .OrderBy(x => x.Position)
                         .ToListAsync()
        };

        return View(model);
    }



    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
                                    .Include(p => p.Category)
                                    .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> LoadMore(int skip = 0, int take = 12)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => (bool)p.IsActive)
            .OrderByDescending(p => p.ProductId)
            .Skip(skip)
            .Take(take)
            .Select(p => new {
                p.ProductId,
                p.ProductName,
                p.Description,
                p.Price,
                p.Image,
                CategoryAlias = p.Category.Alias ?? p.Category.Title.Replace(" ", "-").ToLower()
            })
            .ToListAsync();

        return Json(products);
    }


}
