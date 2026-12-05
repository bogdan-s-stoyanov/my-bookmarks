using MyBookmarks.Common.Enums;

namespace MyBookmarks.Services.DTOs.SupportTicket
{
    public class AdminSupportTicketDetailsDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string? UserEmail { get; set; }

        public SupportTicketStatus Status { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? AdminResponse { get; set; }
    }
}
