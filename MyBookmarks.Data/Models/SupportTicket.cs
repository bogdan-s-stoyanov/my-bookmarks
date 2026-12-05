using Microsoft.AspNetCore.Identity;
using MyBookmarks.Common.Constants.Validation;
using MyBookmarks.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyBookmarks.Data.Models
{
    public class SupportTicket
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(SupportTicketValidationConstants.TitleMaxLength)]
        public string Title { get; set; } = null!;

        public SupportTicketStatus Status { get; set; }
            = SupportTicketStatus.New;

        [Required]
        [MaxLength(SupportTicketValidationConstants.DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        [MaxLength(SupportTicketValidationConstants.AdminResponseMaxLength)]
        public string? AdminResponse { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public IdentityUser User { get; set; } = null!;
    }
}
