using feane.Models;
using Microsoft.AspNetCore.Mvc;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryManagerController : Controller
    {
        private readonly FeaneContext _context;

        public CategoryManagerController(FeaneContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // ================= BLOG CATEGORY =================
        [HttpGet]
        public IActionResult GetBlogCategories()
        {
            return Json(_context.Categories.ToList());
        }

        [HttpPost]
        public IActionResult InsertBlogCategory([FromBody] Category model)
        {
            model.CreatedDate = DateTime.Now;
            model.IsActive = true;
            _context.Categories.Add(model);
            _context.SaveChanges();
            return Json(model);
        }

        [HttpPut]
        public IActionResult UpdateBlogCategory([FromBody] Category model)
        {
            _context.Categories.Update(model);
            _context.SaveChanges();
            return Json(model);
        }

        [HttpDelete]
        public IActionResult DeleteBlogCategory(int Category_id)
        {
            var item = _context.Categories.Find(Category_id);
            if (item == null) return NotFound();
            _context.Categories.Remove(item);
            _context.SaveChanges();
            return Ok();
        }

        // ================= PRODUCT CATEGORY =================
        [HttpGet]
        public IActionResult GetProductCategories()
        {
            return Json(_context.ProductCategories.ToList());
        }

        [HttpPost]
        public IActionResult InsertProductCategory([FromBody] ProductCategory model)
        {
            model.CreatedDate = DateTime.Now;
            model.IsActive = true;
            _context.ProductCategories.Add(model);
            _context.SaveChanges();
            return Json(model);
        }

        [HttpPut]
        public IActionResult UpdateProductCategory([FromBody] ProductCategory model)
        {
            _context.ProductCategories.Update(model);
            _context.SaveChanges();
            return Json(model);
        }

        [HttpDelete]
        public IActionResult DeleteProductCategory(int Category_id)
        {
            var item = _context.ProductCategories.Find(Category_id);
            if (item == null) return NotFound();
            _context.ProductCategories.Remove(item);
            _context.SaveChanges();
            return Ok();
        }
    }
}
