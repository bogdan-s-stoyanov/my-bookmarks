using MyBookmarks.Common.Enums;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class SupportTicketDetailsViewModel
    {
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public SupportTicketStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? AdminResponse { get; set; }
    }
}
