using Microsoft.AspNetCore.Mvc;

namespace MyBookmarks.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
