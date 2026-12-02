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
    }
}
