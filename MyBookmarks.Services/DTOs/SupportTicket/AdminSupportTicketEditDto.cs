using MyBookmarks.Common.Enums;

namespace MyBookmarks.Services.DTOs.SupportTicket
{
    public class AdminSupportTicketEditDto
    {
        public int Id { get; set; }

        public SupportTicketStatus Status { get; set; }

        public string? AdminResponse { get; set; }
    }
}
