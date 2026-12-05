using MyBookmarks.Common.Enums;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class AdminSupportTicketListItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? UserEmail { get; set; }

        public SupportTicketStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
