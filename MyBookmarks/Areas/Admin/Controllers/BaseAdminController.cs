using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Common.Constants;

namespace MyBookmarks.Areas.Admin.Controllers
{
    [Area(AreaConstants.Admin)]
    [Authorize(Roles = RoleConstants.Administrator)]
    public abstract class BaseAdminController : Controller
    {
    }
}
