using MyBookmarks.Services.DTOs.Faq;

namespace MyBookmarks.Services.Contracts
{
    public interface IFaqService
    {
        /// <summary>
        /// Returns all FAQ entries ordered by ID for display.
        /// </summary>
        Task<List<FaqListItemDto>> GetAllAsync();

        /// <summary>
        /// Creates a FAQ entry after trimming the question and answer.
        /// </summary>
        /// <param name="dto">The question and answer, with required fields and length limits already validated.</param>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task CreateAsync(FaqCreateDto dto);

        /// <summary>
        /// Returns the FAQ data needed to populate the edit form.
        /// </summary>
        /// <returns>The entry data, or null if the entry does not exist.</returns>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<FaqEditDto?> GetForEditAsync(int id);

        /// <summary>
        /// Updates a FAQ entry after trimming the question and answer.
        /// </summary>
        /// <param name="dto">The entry ID and updated text, with required fields and length limits already validated.</param>
        /// <returns>False if the entry is missing; otherwise, true after saving.</returns>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<bool> EditAsync(FaqEditDto dto);

        /// <summary>
        /// Deletes a FAQ entry identified by its ID.
        /// </summary>
        /// <returns>False if the ID is not positive or the entry is missing; otherwise, true after deletion.</returns>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<bool> TryDeleteAsync(int id);

        /// <summary>
        /// Returns the FAQ ID and question for deletion confirmation.
        /// </summary>
        /// <returns>The confirmation data, or null if the entry does not exist.</returns>
        /// <remarks>The caller must enforce administrator authorization.</remarks>
        Task<FaqDeleteDto?> GetForDeleteAsync(int id);
    }
}
