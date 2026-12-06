using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Common.Constants;

namespace MyBookmarks.Controllers
{
    /// <summary>
    /// Serves public application pages.
    /// </summary>
    [AllowAnonymous]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole(RoleConstants.Administrator))
            {
                return RedirectToAction(nameof(Index), "Home", new { area = AreaConstants.Admin });
            }

            return View();
        }

    }
}
