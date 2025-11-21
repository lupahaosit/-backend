using BookmasterServer.Model;


namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public sealed class CurrentIssuesResponse(Issue issue)
    {
        public readonly string bookId = issue.Book.Id;
        public readonly string issueId = issue.Id;
        public readonly string title = issue.Book.Title;
        public readonly DateTime dateOfIssue = issue.DateOfIssue;
        public readonly DateTime returnUntil = issue.ReturnUntil;
        public readonly bool isOverdue = issue.IsOverdue;
        public readonly int renewCount = issue.RenewCount;
    }
}