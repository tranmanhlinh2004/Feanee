using Microsoft.AspNetCore.Mvc;
using feane.Models;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly FeaneContext _context;

        public RoleController(FeaneContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var roles = _context.Roles
                .Select(r => new {
                    Id = r.RoleId,
                    Name = r.RoleName
                })
                .ToList();

            return Json(roles);
        }
    }
}
