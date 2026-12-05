using MyBookmarks.Common.Enums;
using MyBookmarks.Data.Models;

namespace MyBookmarks.Data.Repositories.Contracts
{
    public interface ISupportTicketRepository
    {
        /// <summary>
        /// Adds a support ticket and saves the changes to the database.
        /// </summary>
        Task AddAsync(SupportTicket ticket);

        /// <summary>
        /// Returns a page of the user's tickets, ordered by creation time and ID, newest first.
        /// </summary>
        Task<List<SupportTicket>> GetByUserIdAsync(string userId, int take, int skip);

        /// <summary>
        /// Counts all tickets owned by the specified user, before pagination.
        /// </summary>
        Task<int> CountByUserIdAsync(string userId);

        /// <summary>
        /// Retrieves a ticket owned by the specified user.
        /// </summary>
        /// <returns>The ticket, or null if it is missing or belongs to another user.</returns>
        Task<SupportTicket?> GetByIdAsync(string userId, int id);

        /// <summary>
        /// Returns a page of tickets across all users, including their owners, newest first.
        /// </summary>
        /// <param name="status">The status to filter by, or null to include all statuses.</param>
        Task<List<SupportTicket>> GetAllAsync(int take, int skip, SupportTicketStatus? status = null);

        /// <summary>
        /// Counts tickets across all users matching the status filter, before pagination.
        /// </summary>
        /// <param name="status">The status to filter by, or null to include all statuses.</param>
        Task<int> CountAllAsync(SupportTicketStatus? status = null);

        /// <summary>
        /// Retrieves a ticket by ID with its owner for administrative processing.
        /// </summary>
        /// <returns>The ticket, or null if it does not exist.</returns>
        /// <remarks>The caller must enforce administrator authorization; ownership is not checked.</remarks>
        Task<SupportTicket?> GetByIdForAdminAsync(int id);

        /// <summary>
        /// Updates the ticket's status and administrator response and saves the changes.
        /// </summary>
        /// <returns>True if the ticket exists and the save completes; otherwise, false if it is missing.</returns>
        Task<bool> UpdateAsync(int id, SupportTicketStatus status, string? adminResponse);
    }
}
