namespace BookmasterServer.DTO.Request
{
    public class IssueRequest(string? customerId, string? bookId)
    {
        public readonly string customerId = customerId?.Trim() ?? string.Empty;
        public readonly string bookId = bookId?.Trim() ?? string.Empty;
    }
}
