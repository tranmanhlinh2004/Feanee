using feane.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace feane.Controllers
{
    public class AccountController : Controller
    {
        private readonly FeaneContext _context;

        public AccountController(FeaneContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string UserName, string Password)
        {
            var account = _context.Accounts.FirstOrDefault(x =>
                x.UserName == UserName &&
                x.Password == Password &&
                x.IsActive == true);

            if (account == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }

            // 🔑 TẠO CLAIMS
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.AccountId.ToString()),
                new Claim(ClaimTypes.Name, account.UserName),
                new Claim(ClaimTypes.Role, account.RoleId?.ToString() ?? "")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // ===== REDIRECT =====
            if (account.RoleId == 1)
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }

     
        [HttpPost]
        public IActionResult Register(
            string Fullname,
            string Email,
            string UserName,
            string Password,
            string ConfirmPassword
        )

        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View("Login");
            }

            var exists = _context.Accounts.FirstOrDefault(x => x.UserName == UserName);
            if (exists != null)
            {
                ViewBag.Error = "Username đã tồn tại!";
                return View("Login");
            }


            var account = new Account
            {
                UserName = UserName,
                Password = Password,    
                Fullname = Fullname,
                Email = Email,
                RoleId = 3,         
                IsActive = true
            };

            _context.Accounts.Add(account);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }
         


    }
}
