using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.SupportTicket;
using MyBookmarks.ViewModels.SupportTicket;
using System.Security.Claims;

namespace MyBookmarks.Controllers
{
    public class SupportTicketController : Controller
    {
        private readonly ISupportTicketService supportTicketService;

        public SupportTicketController(ISupportTicketService supportTicketService)
        {
            this.supportTicketService = supportTicketService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SupportTicketCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupportTicketCreateViewModel model)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            SupportTicketCreateDto dto = new()
            {
                Title = model.Title,
                Description = model.Description
            };

            await supportTicketService.CreateAsync(userId, dto);

            TempData["SuccessMessage"] = "Your support request has been submitted.";

            return RedirectToAction(nameof(Create));
        }
    }
}
