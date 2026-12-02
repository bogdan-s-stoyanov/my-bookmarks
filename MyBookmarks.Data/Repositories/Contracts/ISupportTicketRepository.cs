using MyBookmarks.Data.Models;

namespace MyBookmarks.Data.Repositories.Contracts
{
    public interface ISupportTicketRepository
    {
        /// <summary>
        /// Adds a support ticket and saves the changes to the database.
        /// </summary>
        Task AddAsync(SupportTicket ticket);
    }
}
