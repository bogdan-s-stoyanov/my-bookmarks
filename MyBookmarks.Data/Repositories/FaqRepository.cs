using Microsoft.EntityFrameworkCore;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;

namespace MyBookmarks.Data.Repositories
{
    public class FaqRepository : IFaqRepository
    {
        private readonly MyBookmarksDbContext dbContext;

        public FaqRepository(MyBookmarksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<List<FaqEntry>> GetAllAsync()
        {
            return await dbContext.FaqEntries
                .AsNoTracking()
                .OrderBy(f => f.Id)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task AddAsync(FaqEntry entry)
        {
            dbContext.FaqEntries.Add(entry);
            await dbContext.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task<FaqEntry?> GetByIdAsync(int id)
        {
            return await dbContext.FaqEntries
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        /// <inheritdoc />
        public async Task<bool> UpdateAsync(int id, string question, string answer)
        {
            FaqEntry? entry = await dbContext.FaqEntries
                .FirstOrDefaultAsync(f => f.Id == id);

            if (entry == null)
            {
                return false;
            }

            entry.Question = question;
            entry.Answer = answer;

            await dbContext.SaveChangesAsync();
            return true;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteAsync(int id)
        {
            FaqEntry? entry = await dbContext.FaqEntries
                .FirstOrDefaultAsync(f => f.Id == id);

            if (entry == null)
            {
                return false;
            }

            dbContext.FaqEntries.Remove(entry);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
