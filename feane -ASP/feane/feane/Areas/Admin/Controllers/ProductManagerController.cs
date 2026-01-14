using feane.Models;
using feane.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductManagerController : Controller
    {
        private readonly FeaneContext _context;

        public ProductManagerController(FeaneContext context)
        {
            _context = context;
        }
        // VIEW
        public IActionResult Index()
        {
            return View();
        }

        // API: GET PRODUCTS
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = (from p in _context.Products
                            join c in _context.ProductCategories
                            on p.CategoryId equals c.CategoryId into pc
                            from c in pc.DefaultIfEmpty()
                            select new
                            {
                                productId = p.ProductId,
                                productName = p.ProductName,
                                image = p.Image,
                                price = p.Price,
                                isActive = p.IsActive,
                                categoryName = c != null ? c.Title : "Chưa phân loại"
                            }).ToList();

            return Json(products);
        }

        // API: GET CATEGORIES
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = _context.ProductCategories
                .Where(x => x.IsActive)
                .Select(x => new {
                    categoryId = x.CategoryId,
                    title = x.Title
                }).ToList();

            return Json(categories);
        }

        [HttpPost]
        public IActionResult Update([FromForm] ProductUpdateVM model)
        {
            var product = _context.Products.Find(model.ProductId);
            if (product == null)
                return BadRequest("Product not found");

            // ====== UPDATE THÔNG TIN CƠ BẢN ======
            product.ProductName = model.ProductName;
            product.Price = model.Price;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;
            product.IsActive = model.IsActive;
            product.ModifiedDate = DateTime.Now;

            // ====== UPDATE ẢNH (NẾU CÓ) ======
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var uploadDir = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/assets/images"
                );

                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                // 🔥 CHỈ LẤY TÊN FILE – KHÔNG LẤY PATH
                var fileName = Path.GetFileName(model.ImageFile.FileName);

                var filePath = Path.Combine(uploadDir, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                model.ImageFile.CopyTo(stream);

                // 🔥 DB CHỈ LƯU TÊN ẢNH
                product.Image = fileName;
            }
            // ❗ KHÔNG có else → không chọn ảnh thì GIỮ ẢNH CŨ

            _context.SaveChanges();
            return Ok();
        }




        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return Ok();
        }
      


    }
}
