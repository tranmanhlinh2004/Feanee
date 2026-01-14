using Microsoft.AspNetCore.Mvc;
using feane.Models;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly FeaneContext _context;

        public EmployeeController(FeaneContext context)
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
            var data = _context.Accounts.ToList();
            return Json(data);
        }

        // INSERT
        [HttpPost]
        public IActionResult Insert([FromBody] Account model)
        {
            _context.Accounts.Add(model);
            _context.SaveChanges();
            return Json(model);
        }

        // UPDATE
        [HttpPut]
        public IActionResult Update([FromBody] Account model)
        {
            _context.Accounts.Update(model);
            _context.SaveChanges();
            return Json(model);
        }

        // DELETE
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var acc = _context.Accounts.Find(id);
            if (acc == null) return NotFound();

            _context.Accounts.Remove(acc);
            _context.SaveChanges();
            return Ok();
        }
    }
}
