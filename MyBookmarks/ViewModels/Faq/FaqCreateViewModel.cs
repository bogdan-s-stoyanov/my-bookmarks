using MyBookmarks.Common.Constants.Validation;
using System.ComponentModel.DataAnnotations;

namespace MyBookmarks.ViewModels.Faq
{
    public class FaqCreateViewModel
    {
        [Required]
        [MaxLength(FaqValidationConstants.QuestionMaxLength)]
        public string Question { get; set; } = null!;

        [Required]
        [MaxLength(FaqValidationConstants.AnswerMaxLength)]
        public string Answer { get; set; } = null!;
    }
}
