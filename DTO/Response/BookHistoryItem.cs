using BookmasterServer.Model;

namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public sealed class BookHistoryItem(Issue issue)
    {
        public readonly string customer = issue.Customer.Name;
        public readonly string dateOfIssue = issue.DateOfIssue.ToString("yyyy-MM-dd");
        public readonly string? returnDate = issue.ReturnDate?.ToString("yyyy-MM-dd");
        public readonly bool isOverdue = issue.ReturnDate != null && issue.ReturnDate > issue.ReturnUntil;
    }
}
