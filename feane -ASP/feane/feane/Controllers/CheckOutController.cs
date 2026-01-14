using feane.Models;
using feane.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static feane.Models.ViewModels.VnpayCheckoutViewModel;

[Authorize]
public class CheckoutController : Controller
{
    private readonly FeaneContext _context;
    private readonly IConfiguration _config;

    public CheckoutController(FeaneContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // GET: /Checkout/{cartId}
    [HttpGet("/Checkout/{cartId}")]
    public async Task<IActionResult> Index(int cartId)
    {
        var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var cart = await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c =>
                c.CartId == cartId &&
                c.AccountId == accountId
            );

        if (cart == null)
            return NotFound();

        var vm = new CheckoutViewModel
        {
            CartId = cart.CartId,
            Items = cart.CartItems.Select(ci => new CheckoutItemVM
            {
                ProductName = ci.Product.ProductName,
                Image = ci.Product.Image,
                Quantity = ci.Quantity,
                Price = ci.UnitPrice
            }).ToList()
        };

        return View(vm);
    }


    [HttpPost]
    public IActionResult PayWithVnpay([FromBody] VnpayCheckoutVM req)
    {
        int accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        // 1️⃣ Lấy cart ACTIVE
        var cart = _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefault(c => c.AccountId == accountId);

        if (cart == null || !cart.CartItems.Any())
            return BadRequest("Giỏ hàng trống");

        // 2️⃣ Tính tiền TỪ DB
        decimal subTotal = cart.CartItems.Sum(x => x.UnitPrice * x.Quantity);
        decimal discount = (decimal)cart.DiscountAmount;
        decimal total = Math.Max(subTotal - discount, 0);

        // 3️⃣ Tạo Order (Pending)
        var order = new Order
        {
            AccountId = accountId,
            FullName = req.FullName,
            Phone = req.Phone,
            Address = req.Address,
            SubTotal = subTotal,
            DiscountAmount = discount,
            TotalAmount = total,
            PaymentMethod = "VNPAY",
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        // 4️⃣ Tạo URL VNPAY
        var vnpay = new VnpayLibrary();

        vnpay.AddRequestData("vnp_Version", "2.1.0");
        vnpay.AddRequestData("vnp_Command", "pay");
        vnpay.AddRequestData("vnp_TmnCode", _config["Vnpay:TmnCode"]);
        vnpay.AddRequestData("vnp_Amount", ((long)(total * 100)).ToString());
        vnpay.AddRequestData("vnp_CurrCode", "VND");
        vnpay.AddRequestData("vnp_TxnRef", order.OrderId.ToString());
        vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toán đơn #{order.OrderId}");
        vnpay.AddRequestData("vnp_OrderType", "other");
        vnpay.AddRequestData("vnp_Locale", "vn");
        vnpay.AddRequestData("vnp_ReturnUrl", _config["Vnpay:ReturnUrl"]);
        vnpay.AddRequestData("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress.ToString());
        vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));

        string paymentUrl = vnpay.CreateRequestUrl(
            _config["Vnpay:BaseUrl"],
            _config["Vnpay:HashSecret"]
        );

        return Json(new { url = paymentUrl });
    }


    [HttpGet]
    public IActionResult VnpayReturn()
    {
        var vnpayData = Request.Query
            .Where(x => x.Key.StartsWith("vnp_"))
            .ToDictionary(x => x.Key, x => x.Value.ToString());

        string secureHash = vnpayData["vnp_SecureHash"];
        vnpayData.Remove("vnp_SecureHash");
        vnpayData.Remove("vnp_SecureHashType");

        var vnpay = new VnpayLibrary();
        string signData = string.Join("&", vnpayData.Select(kv => $"{kv.Key}={kv.Value}"));
        string checkHash = VnpayLibrary.HmacSHA512(
            _config["Vnpay:HashSecret"], signData);

        if (secureHash != checkHash)
            return View("Fail");

        int orderId = int.Parse(vnpayData["vnp_TxnRef"]);
        string responseCode = vnpayData["vnp_ResponseCode"];

        var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);
        if (order == null) return View("Fail");

        if (responseCode == "00")
        {
            order.Status = "Paid";

            // Clear cart
            var cart = _context.Carts
                .Include(c => c.CartItems)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefault(c => c.AccountId == order.AccountId);

            _context.CartItems.RemoveRange(cart.CartItems);
        }
        else
        {
            order.Status = "Failed";
        }

        _context.SaveChanges();

        return View("Success", order);
    }


    [HttpPost]
    [Authorize]
    public IActionResult CheckoutCOD([FromBody] CheckoutRequestVM req)
    {
        int accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        string orderCode = "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss");

        // 1️⃣ Lấy cart ACTIVE
        var cart = _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefault(c => c.AccountId == accountId);

        if (cart == null || !cart.CartItems.Any())
            return BadRequest("Giỏ hàng trống");

        // 2️⃣ Tính tiền từ DB
        decimal subTotal = cart.CartItems.Sum(x => x.UnitPrice * x.Quantity);
        decimal discount = (decimal)cart.DiscountAmount;
        decimal total = Math.Max(subTotal - discount, 0);

        // 3️⃣ Tạo Order
        var order = new Order
        {
            OrderCode = orderCode,
            AccountId = accountId,
            IsActive = true,
            FullName = req.FullName,
            Phone = req.Phone,
            Address = req.Address,
            SubTotal = subTotal,
            DiscountAmount = discount,
            TotalAmount = total,
            PaymentMethod = "COD",
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        // 4️⃣ OrderItems
        var orderDetails = cart.CartItems.Select(ci => new OrderDetail
        {
            OrderId = order.OrderId,
            ProductId = ci.ProductId,
            Quantity = ci.Quantity,
            UnitPrice = ci.UnitPrice,
            LineTotal = ci.UnitPrice * ci.Quantity
        }).ToList();

        _context.OrderDetails.AddRange(orderDetails);


        // 5️⃣ Clear cart
        _context.CartItems.RemoveRange(cart.CartItems);
        cart.SubTotal = 0;
        cart.DiscountAmount = 0;
        cart.TotalAmount = 0;
        cart.VoucherCode = null;

        _context.SaveChanges();

        return Json(new
        {
            success = true,
            orderId = order.OrderId
        });
    }

}
