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

        /// <summary>
        /// Retrieves a FAQ entry by ID without tracking changes.
        /// </summary>
        /// <returns>The entry, or null if it does not exist.</returns>
        Task<FaqEntry?> GetByIdAsync(int id);

        /// <summary>
        /// Updates a FAQ entry's question and answer and saves the changes.
        /// </summary>
        /// <returns>False if the entry is missing; otherwise, true after saving.</returns>
        Task<bool> UpdateAsync(int id, string question, string answer);

        /// <summary>
        /// Deletes a FAQ entry and saves the changes to the database.
        /// </summary>
        /// <returns>False if the entry is missing; otherwise, true after saving.</returns>
        Task<bool> DeleteAsync(int id);
    }
}
