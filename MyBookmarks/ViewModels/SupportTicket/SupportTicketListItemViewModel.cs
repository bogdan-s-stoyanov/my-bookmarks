using MyBookmarks.Common.Enums;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class SupportTicketListItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public SupportTicketStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
