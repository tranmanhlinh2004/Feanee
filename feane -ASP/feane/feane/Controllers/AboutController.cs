using Microsoft.AspNetCore.Mvc;

namespace feane.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
