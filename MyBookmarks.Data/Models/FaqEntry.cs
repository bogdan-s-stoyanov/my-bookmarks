using MyBookmarks.Common.EntityValidation;
using System.ComponentModel.DataAnnotations;

namespace MyBookmarks.Data.Models
{
    public class FaqEntry
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(FaqValidationConstants.QuestionMaxLength)]
        public string Question { get; set; } = null!;

        [Required]
        [MaxLength(FaqValidationConstants.AnswerMaxLength)]
        public string Answer { get; set; } = null!;
    }
}
