using MyBookmarks.Services.DTOs.SupportTicket;

namespace MyBookmarks.Services.Contracts
{
    public interface ISupportTicketService
    {
        /// <summary>
        /// Creates a new ticket owned by the specified user.
        /// </summary>
        Task CreateAsync(string userId, SupportTicketCreateDto dto);
    }
}
