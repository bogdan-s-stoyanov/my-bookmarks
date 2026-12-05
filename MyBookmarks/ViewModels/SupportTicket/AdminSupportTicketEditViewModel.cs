using MyBookmarks.Common.Constants.Validation;
using MyBookmarks.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class AdminSupportTicketEditViewModel
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [EnumDataType(typeof(SupportTicketStatus))]
        public SupportTicketStatus Status { get; set; }

        [Display(Name = "Support response")]
        [MaxLength(SupportTicketValidationConstants.AdminResponseMaxLength)]
        public string? AdminResponse { get; set; }
    }
}
