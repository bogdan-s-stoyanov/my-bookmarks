namespace MyBookmarks.ViewModels.Shared
{
    public class PageHeadingViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Icon { get; set; } = "edit";

        public bool IsCompact { get; set; }
    }
}
