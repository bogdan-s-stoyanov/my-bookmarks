using Microsoft.EntityFrameworkCore;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;

namespace MyBookmarks.Data.Repositories
{
    public class SupportTicketRepository : ISupportTicketRepository
    {
        private readonly MyBookmarksDbContext dbContext;

        public SupportTicketRepository(MyBookmarksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task AddAsync(SupportTicket ticket)
        {
            dbContext.SupportTickets.Add(ticket);
            await dbContext.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task<List<SupportTicket>> GetByUserIdAsync(string userId, int take, int skip)
        {
            return await dbContext.SupportTickets
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedOn)
                .ThenByDescending(t => t.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<int> CountByUserIdAsync(string userId)
        {
            return await dbContext.SupportTickets
                .CountAsync(t => t.UserId == userId);
        }

        /// <inheritdoc />
        public async Task<SupportTicket?> GetByIdAsync(string userId, int id)
        {
            return await dbContext.SupportTickets
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }
    }
}
