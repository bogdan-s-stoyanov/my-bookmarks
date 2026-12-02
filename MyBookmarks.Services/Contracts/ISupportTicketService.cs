using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.DTOs.SupportTicket;

namespace MyBookmarks.Services.Contracts
{
    public interface ISupportTicketService
    {
        /// <summary>
        /// Creates a new ticket owned by the specified user.
        /// </summary>
        Task CreateAsync(string userId, SupportTicketCreateDto dto);

        /// <summary>
        /// Returns a page of the user's tickets, newest first.
        /// </summary>
        /// <param name="userId">The ticket owner's ID.</param>
        /// <param name="pageNumber">The requested page, starting at 1; adjusted to the available range.</param>
        /// <returns>The ticket summaries and pagination information, with an empty list if no tickets exist.</returns>
        Task<PagedResultDto<SupportTicketListItemDto>> GetUserTicketsAsync(string userId, int pageNumber);

        /// <summary>
        /// Returns the details of a ticket owned by the specified user.
        /// </summary>
        /// <returns>The ticket details, or null if the ticket is missing or belongs to another user.</returns>
        Task<SupportTicketDetailsDto?> GetDetailsAsync(string userId, int id);
    }
}
