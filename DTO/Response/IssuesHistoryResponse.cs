using BookmasterServer.Model;


namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public sealed class IssuesHistoryResponse(Issue issue)
    {
        public readonly string bookId = issue.Book.Id;
        public readonly string title = issue.Book.Title;
        public readonly DateTime dateOfIssue = issue.DateOfIssue;
        public readonly DateTime returnDate = issue.ReturnUntil;
        public readonly bool isOverdue = issue.IsOverdue;
    }
}