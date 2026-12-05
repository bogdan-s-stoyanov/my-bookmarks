using MyBookmarks.Common.Enums;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class AdminSupportTicketIndexViewModel
    {
        public List<AdminSupportTicketListItemViewModel> Tickets { get; set; } = new();

        public SupportTicketStatus? Status { get; set; }

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        /// <summary>
        /// Total page count; zero when there are no results.
        /// </summary>
        /// <remarks>
        /// PageSize must be positive.
        /// </remarks>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
