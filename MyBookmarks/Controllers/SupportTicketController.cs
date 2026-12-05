using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.Pagination;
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
        public async Task<IActionResult> Index(int pageNumber = 1)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            PagedResultDto<SupportTicketListItemDto> page = await supportTicketService
                .GetUserTicketsAsync(userId, pageNumber);

            SupportTicketIndexViewModel model = new()
            {
                Tickets = page.Items
                    .Select(t => new SupportTicketListItemViewModel
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Status = t.Status,
                        CreatedOn = t.CreatedOn
                    })
                    .ToList(),

                TotalCount = page.TotalCount,
                PageNumber = page.PageNumber,
                PageSize = page.PageSize
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid support ticket id.");
            }

            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            SupportTicketDetailsDto? ticket = await supportTicketService.GetDetailsAsync(userId, id);

            if (ticket == null)
            {
                return NotFound();
            }

            SupportTicketDetailsViewModel model = new()
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedOn = ticket.CreatedOn,
                AdminResponse = ticket.AdminResponse
            };

            return View(model);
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

            TempData["SuccessMessage"] = "Your message has been sent to support.";

            return RedirectToAction(nameof(Index));
        }
    }
}
