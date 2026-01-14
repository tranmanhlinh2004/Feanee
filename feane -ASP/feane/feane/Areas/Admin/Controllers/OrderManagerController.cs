using feane.Models;
using feane.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderManagerController : Controller
    {
        private readonly FeaneContext _context;

        public OrderManagerController(FeaneContext context)
        {
            _context = context;
        }

        // ===================== DANH SÁCH ĐƠN HÀNG =====================
        public IActionResult Index()
        {
            var orders = _context.Orders
                .Where(o => (bool)o.IsActive)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListVM
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    OrderStatus = o.OrderStatus,
                    OrderDate = o.CreatedAt,
                    TotalAmount = o.TotalAmount
                })
                .ToList();

            return View(orders);
        }



        [HttpGet]
        public IActionResult GetOrderDetail(int id)
        {
            var details = _context.OrderDetails   // ✅ ĐÚNG BẢNG
                .Include(d => d.Product)         // ✅ navigation
                .Where(d => d.OrderId == id)
                .Select(d => new
                {
                    productName = d.Product.ProductName,
                    quantity = d.Quantity,
                    price = d.UnitPrice,
                    totalPrice = d.Quantity * d.UnitPrice // ✅ TÍNH TAY
                })
                .ToList();

            return Json(details);
        }



    }
}
