namespace MyBookmarks.Services.DTOs.Faq
{
    public class FaqEditDto
    {
        public int Id { get; set; }

        public string Question { get; set; } = null!;

        public string Answer { get; set; } = null!;
    }
}
