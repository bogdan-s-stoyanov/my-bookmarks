using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.Faq;

namespace MyBookmarks.Services
{
    public class FaqService : IFaqService
    {
        private readonly IFaqRepository faqRepository;

        public FaqService(IFaqRepository faqRepository)
        {
            this.faqRepository = faqRepository;
        }

        /// <inheritdoc />
        public async Task<List<FaqListItemDto>> GetAllAsync()
        {
            List<FaqEntry> entries = await faqRepository.GetAllAsync();

            return entries
                .Select(f => new FaqListItemDto
                {
                    Id = f.Id,
                    Question = f.Question,
                    Answer = f.Answer
                })
                .ToList();
        }

        /// <inheritdoc />
        public async Task CreateAsync(FaqCreateDto dto)
        {
            FaqEntry entry = new()
            {
                Question = dto.Question.Trim(),
                Answer = dto.Answer.Trim()
            };

            await faqRepository.AddAsync(entry);
        }
    }
}
