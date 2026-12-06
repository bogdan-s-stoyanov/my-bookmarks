using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBookmarks.ViewModels;
using System.Diagnostics;

namespace MyBookmarks.Controllers
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true)]
    public class ErrorController : Controller
    {
        // Re-execution retains the original HTTP method. This action only renders an error page.
        [IgnoreAntiforgeryToken]
        [Route("Error/{statusCode:int}")]
        public IActionResult Show([FromRoute] int statusCode)
        {
            if (statusCode < 400 || statusCode > 599)
            {
                statusCode = StatusCodes.Status404NotFound;
            }

            Response.StatusCode = statusCode;

            ErrorViewModel model = new()
            {
                StatusCode = statusCode,
                RequestId = statusCode >= 500
                    ? Activity.Current?.Id ?? HttpContext.TraceIdentifier
                    : null
            };

            switch (statusCode)
            {
                case StatusCodes.Status404NotFound:
                {
                    model.Title = "Page not found";
                    model.Message = "The page or item you're looking for doesn't exist or is no longer available.";
                    return View("~/Views/Shared/NotFound.cshtml", model);
                }

                case StatusCodes.Status400BadRequest:
                {
                    model.Title = "Invalid request";
                    model.Message = "We couldn't process the supplied information. Please check it and try again.";
                    break;
                }

                case StatusCodes.Status403Forbidden:
                {
                    model.Title = "Access denied";
                    model.Message = "You don't have permission to access this resource.";
                    break;
                }

                case StatusCodes.Status500InternalServerError:
                {
                    model.Title = "Something went wrong";
                    model.Message = "We couldn't complete your request. Please try again later.";
                    break;
                }

                default:
                {
                    model.Title = "Unable to complete the request";
                    model.Message = "Please return to the home page and try again later.";
                    break;
                }
            }

            return View("~/Views/Shared/Error.cshtml", model);
        }

        // An anonymous fallback avoids challenging guests to sign in for a nonexistent URL.
        [IgnoreAntiforgeryToken]
        public IActionResult NotFoundPage()
        {
            return Show(StatusCodes.Status404NotFound);
        }
    }
}
