using Microsoft.AspNetCore.Http;

namespace feane.ViewModels
{
    public class ProductUpdateVM
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        // 🔥 ÉP KIỂU RÕ
        public bool IsActive { get; set; }

        public int? CategoryId { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageFile { get; set; }
    }

}
