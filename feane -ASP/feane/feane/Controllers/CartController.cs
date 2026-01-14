using feane.Models;
using feane.Models.ViewModels;
using feane.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace feane.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly FeaneContext _context;

        public CartController(FeaneContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = await _context.Carts
    .Include(c => c.CartItems)
        .ThenInclude(ci => ci.Product)
    .OrderByDescending(c => c.CreatedAt)
    .FirstOrDefaultAsync(c => c.AccountId == accountId);


            if (cart == null)
                return View(new CartViewModel());

            var vm = new CartViewModel
            {
                CartId = cart.CartId,
                Items = cart.CartItems.Select(ci => new CartItemVM
                {
                    CartItemId = ci.CartItemId,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.ProductName,
                    Image = ci.Product.Image,
                    UnitPrice = ci.UnitPrice,
                    Quantity = ci.Quantity
                }).ToList()
            };

            return View(vm);
        }


        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(new { message = "Vui lòng đăng nhập" });
            }

            int accountId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );

            var cart = _context.Carts
                .FirstOrDefault(c => c.AccountId == accountId);

            if (cart == null)
            {
                cart = new Cart
                {
                    AccountId = accountId,
                    CreatedAt = DateTime.Now
                };

                _context.Carts.Add(cart);
                _context.SaveChanges(); 
            }
            var product = _context.Products
                .FirstOrDefault(p => p.ProductId == productId);

            if (product == null)
            {
                return BadRequest("Sản phẩm không tồn tại");
            }

            var cartItem = _context.CartItems
                .FirstOrDefault(ci =>
                    ci.CartId == cart.CartId &&
                    ci.ProductId == productId
                );

            if (cartItem != null)
            {
                cartItem.Quantity += 1;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = 1,
                    UnitPrice = (decimal)product.Price
                };


                _context.CartItems.Add(cartItem);
            }

            _context.SaveChanges();

            return Ok(new { success = true });
        }



        [HttpGet]
        public IActionResult GetMiniCart()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new
                {
                    items = new List<object>(),
                    totalQuantity = 0,
                    totalPrice = 0
                });
            }

            int accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var items = _context.CartItems
                .Where(ci => ci.Cart.AccountId == accountId)
                .Select(ci => new
                {
                    productId = ci.ProductId,
                    name = ci.Product.ProductName,
                    image = "/assets/images/" + ci.Product.Image,
                    price = ci.UnitPrice,
                    quantity = ci.Quantity,
                    total = ci.UnitPrice * ci.Quantity
                })
                .ToList();


            return Json(new
            {
                items,
                totalQuantity = items.Sum(x => x.quantity),
                totalPrice = items.Sum(x => x.total)
            });
        }


        [HttpPost]
        public IActionResult RemoveItem(int productId)
        {
            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = _context.Carts
                .FirstOrDefault(x => x.AccountId == accountId);

            if (cart == null)
                return Json(new { success = false });

            var item = _context.CartItems
                .FirstOrDefault(x => x.CartId == cart.CartId && x.ProductId == productId);

            if (item == null)
                return Json(new { success = false });

            _context.CartItems.Remove(item);
            _context.SaveChanges(); // 🔥 BẮT BUỘC

            return Json(new { success = true });
        }




        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int change)
        {
            var accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = _context.Carts.FirstOrDefault(c => c.AccountId == accountId);
            if (cart == null)
                return Json(new { success = false });

            var item = _context.CartItems
                .FirstOrDefault(x => x.CartId == cart.CartId && x.ProductId == productId);

            if (item == null)
                return Json(new { success = false });

            item.Quantity += change;

            if (item.Quantity <= 0)
            {
                _context.CartItems.Remove(item);
            }

            // 👉 Save 1 lần duy nhất
            _context.SaveChanges();

            // 👉 Tính subtotal sau khi DB đã ổn định
            var subTotal = _context.CartItems
                .Where(x => x.CartId == cart.CartId)
                .Sum(x => x.UnitPrice * x.Quantity);

            return Json(new
            {
                success = true,
                quantity = item.Quantity > 0 ? item.Quantity : 0,
                itemTotal = item.Quantity > 0 ? item.UnitPrice * item.Quantity : 0,
                subTotal = subTotal
            });
        }


        [HttpPost]
        public IActionResult ApplyVoucher([FromBody] ApplyVoucherRequest req)
        {
            int accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var cart = _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.AccountId == accountId);

            if (cart == null)
                return Json(new { success = false, message = "Giỏ hàng không tồn tại" });

            var voucher = _context.Vouchers.FirstOrDefault(v =>
                v.Code == req.Code &&
                v.IsActive == true &&
                DateTime.Now >= v.StartDate &&
                DateTime.Now <= v.EndDate &&
                v.UsedCount < v.Quantity
            );

            if (voucher == null)
                return Json(new { success = false, message = "Mã giảm giá không hợp lệ" });

            var subTotal = cart.CartItems.Sum(x => x.UnitPrice * x.Quantity);

            if (subTotal < voucher.MinOrderAmount)
                return Json(new { success = false, message = "Đơn hàng chưa đạt giá trị tối thiểu" });

            decimal discount = voucher.DiscountType == "Percent"
                ? Math.Min(subTotal * voucher.DiscountValue / 100, voucher.MaxDiscount ?? decimal.MaxValue)
                : voucher.DiscountValue;

            cart.SubTotal = subTotal;
            cart.DiscountAmount = discount;
            cart.VoucherCode = voucher.Code;
            cart.TotalAmount = Math.Max(subTotal - discount, 0);

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                discount,
                total = cart.TotalAmount
            });
        }





    }
}
