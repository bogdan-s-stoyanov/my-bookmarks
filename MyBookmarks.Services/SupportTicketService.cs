using MyBookmarks.Common.Enums;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.SupportTicket;

namespace MyBookmarks.Services
{
    public class SupportTicketService : ISupportTicketService
    {
        private readonly ISupportTicketRepository supportTicketRepository;

        public SupportTicketService(ISupportTicketRepository supportTicketRepository)
        {
            this.supportTicketRepository = supportTicketRepository;
        }

        /// <inheritdoc />
        public async Task CreateAsync(string userId, SupportTicketCreateDto dto)
        {
            SupportTicket ticket = new()
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                UserId = userId,
                CreatedOn = DateTime.UtcNow,
                Status = SupportTicketStatus.New
            };

            await supportTicketRepository.AddAsync(ticket);
        }
    }
}
