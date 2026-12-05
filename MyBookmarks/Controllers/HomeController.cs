using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Common.Constants;
using MyBookmarks.ViewModels;
using System.Diagnostics;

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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
