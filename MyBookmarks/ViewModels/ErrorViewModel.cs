namespace MyBookmarks.ViewModels
{
    public class ErrorViewModel
    {
        public int StatusCode { get; set; } = 500;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Identifies the failed request for correlation with application logs.
        /// </summary>
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
