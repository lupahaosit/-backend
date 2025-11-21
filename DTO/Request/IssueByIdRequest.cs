namespace BookmasterServer.DTO.Request
{
    public class IssueByIdRequest(string? issueId)
    {
        public readonly string issueId = issueId?.Trim() ?? string.Empty;
    }
}
