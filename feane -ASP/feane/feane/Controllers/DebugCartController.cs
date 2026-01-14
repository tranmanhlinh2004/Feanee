using Microsoft.AspNetCore.Mvc;

namespace feane.Controllers
{
    public class DebugCartController : Controller
    {
        [HttpGet]
        public IActionResult Auth()
        {
            return Json(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,
                Name = User.Identity?.Name,
                Claims = User.Claims.Select(c => new
                {
                    c.Type,
                    c.Value
                })
            });
        }
    }
}
