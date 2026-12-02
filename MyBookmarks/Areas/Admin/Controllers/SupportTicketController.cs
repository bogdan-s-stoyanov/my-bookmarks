using Microsoft.AspNetCore.Mvc;
using MyBookmarks.Common.Enums;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.DTOs.SupportTicket;
using MyBookmarks.ViewModels.SupportTicket;

namespace MyBookmarks.Areas.Admin.Controllers
{
    public class SupportTicketController : BaseAdminController
    {
        private readonly ISupportTicketService supportTicketService;

        public SupportTicketController(ISupportTicketService supportTicketService)
        {
            this.supportTicketService = supportTicketService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, SupportTicketStatus? status = null)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid page number or support ticket status.");
            }

            if (status.HasValue && !Enum.IsDefined(status.Value))
            {
                return BadRequest("Invalid support ticket status.");
            }

            PagedResultDto<AdminSupportTicketListItemDto> page = await supportTicketService
                .GetAllTicketsAsync(pageNumber, status);

            AdminSupportTicketIndexViewModel model = new()
            {
                Tickets = page.Items
                    .Select(t => new AdminSupportTicketListItemViewModel
                    {
                        Id = t.Id,
                        Title = t.Title,
                        UserEmail = t.UserEmail,
                        Status = t.Status,
                        CreatedOn = t.CreatedOn
                    })
                    .ToList(),

                Status = status,
                TotalCount = page.TotalCount,
                PageNumber = page.PageNumber,
                PageSize = page.PageSize
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return BadRequest("Invalid support ticket id.");
            }

            AdminSupportTicketDetailsDto? ticket = await supportTicketService
                .GetDetailsForAdminAsync(id);

            if (ticket == null)
            {
                return NotFound();
            }

            AdminSupportTicketDetailsViewModel model = new()
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                UserEmail = ticket.UserEmail,
                Status = ticket.Status,
                CreatedOn = ticket.CreatedOn,
                AdminResponse = ticket.AdminResponse
            };

            return View(model);
        }
    }
}
