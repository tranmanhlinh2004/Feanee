using feane.Models;
using Microsoft.EntityFrameworkCore;

public class ChatbotKnowledgeService
{
    private readonly FeaneContext _db;

    public ChatbotKnowledgeService(FeaneContext db)
    {
        _db = db;
    }

    public string BuildContext()
    {
        var blogs = _db.Blogs
            .OrderByDescending(b => b.CreatedDate)
            .Take(5)
            .Select(b => $"Bài viết: {b.Title}. Mô tả: {b.Descipption}")
            .ToList();

        var products = _db.Products
            .Take(10)
            .Select(p => $"Món: {p.ProductName}, Giá: {p.Price:n0}đ")
            .ToList();

        return string.Join("\n", blogs.Concat(products));
    }
}
