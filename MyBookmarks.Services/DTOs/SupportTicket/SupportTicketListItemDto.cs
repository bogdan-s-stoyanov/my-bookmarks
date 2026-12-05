using MyBookmarks.Common.Enums;

namespace MyBookmarks.Services.DTOs.SupportTicket
{
    public class SupportTicketListItemDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public SupportTicketStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
