using feane.Models;
using Microsoft.AspNetCore.Mvc;

namespace feane.Controllers
{
    public class ContactController : Controller
    {
        private readonly FeaneContext _context;

        public ContactController(FeaneContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Send(ContactViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ!" });

                // Kiểm tra số điện thoại
                if (string.IsNullOrEmpty(model.Phone) || !model.Phone.All(char.IsDigit))
                    return Json(new { success = false, message = "Số điện thoại chỉ được chứa số!" });

                if (model.Phone.Length < 9 || model.Phone.Length > 10)
                    return Json(new { success = false, message = "Số điện thoại phải có 9–10 chữ số!" });

                var ct = new Contact
                {
                    Name = model.Name,
                    Phone = model.Phone,
                    Email = model.Email,
                    Message = model.Message,
                    IsRead = false,
                    CreatedDate = DateTime.Now
                };

                _context.Contacts.Add(ct);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
