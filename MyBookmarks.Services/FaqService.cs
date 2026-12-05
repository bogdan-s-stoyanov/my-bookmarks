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

        /// <inheritdoc />
        public async Task<FaqEditDto?> GetForEditAsync(int id)
        {
            FaqEntry? entry = await faqRepository.GetByIdAsync(id);

            if (entry == null)
            {
                return null;
            }

            return new FaqEditDto
            {
                Id = entry.Id,
                Question = entry.Question,
                Answer = entry.Answer
            };
        }

        /// <inheritdoc />
        public async Task<bool> EditAsync(FaqEditDto dto)
        {
            if (dto.Id <= 0)
            {
                return false;
            }

            return await faqRepository.UpdateAsync(dto.Id, dto.Question.Trim(), dto.Answer.Trim());
        }

        /// <inheritdoc />
        public async Task<bool> TryDeleteAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return await faqRepository.DeleteAsync(id);
        }

        /// <inheritdoc />
        public async Task<FaqDeleteDto?> GetForDeleteAsync(int id)
        {
            FaqEntry? entry = await faqRepository.GetByIdAsync(id);

            if (entry == null)
            {
                return null;
            }

            return new FaqDeleteDto
            {
                Id = entry.Id,
                Question = entry.Question
            };
        }
    }
}
