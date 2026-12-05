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
    }
}
