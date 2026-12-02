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
    }
}
