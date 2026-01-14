using feane.Models;
using Microsoft.AspNetCore.Mvc;

namespace feane.Views.ViewComponents
{
    public class MenuTopViewComponent : ViewComponent
    {
        private readonly FeaneContext _context;
        public MenuTopViewComponent(FeaneContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = _context.ParentMenus.Where(m => (bool)m.IsActive).OrderBy(m => m.Position).ToList();
            return await Task.FromResult<IViewComponentResult>(View(items));
        }
    }
}
