using MyBookmarks.Common.Enums;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class AdminSupportTicketDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        // IdentityUser.Email is nullable, even though our registration requires an email.
        public string? UserEmail { get; set; }

        public SupportTicketStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? AdminResponse { get; set; }
    }
}
