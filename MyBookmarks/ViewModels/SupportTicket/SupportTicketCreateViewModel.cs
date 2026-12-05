using MyBookmarks.Common.Constants.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBookmarks.ViewModels.SupportTicket
{
    public class SupportTicketCreateViewModel
    {
        [Required]
        [MaxLength(SupportTicketValidationConstants.TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(SupportTicketValidationConstants.DescriptionMaxLength)]
        public string Description { get; set; } = null!;
    }
}
