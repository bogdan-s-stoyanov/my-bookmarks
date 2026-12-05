using System.ComponentModel.DataAnnotations;

namespace MyBookmarks.ViewModels.Faq
{
    public class FaqDeleteViewModel
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        public string Question { get; set; } = null!;
    }
}
