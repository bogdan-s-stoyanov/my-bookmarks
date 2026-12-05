using MyBookmarks.Data.Models;

namespace MyBookmarks.Data.Repositories.Contracts
{
    public interface IFaqRepository
    {
        /// <summary>
        /// Returns all FAQ entries ordered by ID for display.
        /// </summary>
        Task<List<FaqEntry>> GetAllAsync();

        /// <summary>
        /// Adds a FAQ entry and saves the changes to the database.
        /// </summary>
        Task AddAsync(FaqEntry entry);
    }
}
