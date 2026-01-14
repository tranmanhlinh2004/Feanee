using feane.Models;

namespace feane.Services
{
    public class ChatbotDataService
    {
        private readonly FeaneContext _db;

        public ChatbotDataService(FeaneContext db)
        {
            _db = db;
        }

        // 🔥 HỎI GIÁ
        public string GetPrice(string message)
        {
            var clean = message
                .Replace("giá", "")
                .Replace("bao nhiêu", "")
                .Replace("của", "")
                .Trim()
                .ToLower();

            var product = _db.Products
                .AsEnumerable()
                .FirstOrDefault(p =>
                    clean.Contains(p.ProductName.ToLower()) ||
                    p.ProductName.ToLower().Contains(clean)
                );

            return product == null
                ? "❌ Không tìm thấy món bạn hỏi."
                : $"💰 Giá của {product.ProductName} là {product.Price:n0}đ.";
        }

        // 📋 MENU
        public string GetMenu()
        {
            return string.Join("\n",
                _db.Products
                   .Take(5)
                   .Select(p => $"• {p.ProductName} – {p.Price:n0}đ"));
        }

        // 📰 BLOG
        public string GetBlogs()
        {
            return string.Join("\n",
                _db.Blogs
                   .OrderByDescending(b => b.CreatedDate)
                   .Take(3)
                   .Select(b => $"• {b.Title}"));
        }
    }

}
