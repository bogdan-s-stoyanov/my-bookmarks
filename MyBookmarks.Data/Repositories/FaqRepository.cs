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
    }
}
