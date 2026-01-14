using feane.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace feane.ViewComponents
{
    public class ProductViewComponent : ViewComponent
    {
        private readonly FeaneContext _context;
        public ProductViewComponent(FeaneContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = await _context.Products
                .Include(m => m.Category)
                .Where(m => m.IsActive == true)
                .OrderByDescending(m => m.ProductId)
                .Take(9)
                .ToListAsync();

            return View(items);
        }


    }
}

