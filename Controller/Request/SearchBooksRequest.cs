namespace BookmasterServer.Controller.Request
{

    public class SearchBooksRequest(string? title, string? author, string? subject, int pageSize, int page)
    {
        public readonly string title = title?.Trim() ?? string.Empty;
        public readonly string author = author?.Trim() ?? string.Empty;
        public readonly string subject = subject?.Trim() ?? string.Empty;
        public readonly int pageSize = pageSize;
        public readonly int page = page;
    }
}