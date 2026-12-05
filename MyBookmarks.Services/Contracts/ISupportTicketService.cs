using MyBookmarks.Common.Enums;
using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.DTOs.SupportTicket;
using MyBookmarks.Services.Results;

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

        /// <summary>
        /// Returns a page of tickets across all users for administrative review, newest first.
        /// </summary>
        /// <param name="pageNumber">The requested page, starting at 1; adjusted to the available range.</param>
        /// <param name="status">The status to filter by, or null to include all statuses.</param>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<PagedResultDto<AdminSupportTicketListItemDto>> GetAllTicketsAsync(int pageNumber, SupportTicketStatus? status = null);

        /// <summary>
        /// Returns ticket details, including the owner's email, for administrative review.
        /// </summary>
        /// <returns>The ticket details, or null if the ticket does not exist.</returns>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<AdminSupportTicketDetailsDto?> GetDetailsForAdminAsync(int id);

        /// <summary>
        /// Updates a ticket's status and administrator response after validating their values.
        /// </summary>
        /// <returns>Success, NotFound, InvalidStatus, or ResponseTooLong.</returns>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<SupportTicketEditResult> EditAsync(AdminSupportTicketEditDto dto);
    }
}
