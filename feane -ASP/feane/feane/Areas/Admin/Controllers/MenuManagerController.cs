using Microsoft.AspNetCore.Mvc;
using feane.Models;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MenuManagerController : Controller
    {
        private readonly FeaneContext _context;

        public MenuManagerController(FeaneContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.ParentMenus
                .OrderBy(x => x.Position)
                .ToList();

            return Json(data);
        }

        // INSERT
        [HttpPost]
        public IActionResult Insert([FromBody] ParentMenu model)
        {
            _context.ParentMenus.Add(model);
            _context.SaveChanges();
            return Json(model);
        }

        // UPDATE
        [HttpPut]
        public IActionResult Update([FromBody] ParentMenu model)
        {
            _context.ParentMenus.Update(model);
            _context.SaveChanges();
            return Json(model);
        }

        // DELETE
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var menu = _context.ParentMenus.Find(id);
            if (menu == null) return NotFound();

            _context.ParentMenus.Remove(menu);
            _context.SaveChanges();
            return Ok();
        }
    }
}
