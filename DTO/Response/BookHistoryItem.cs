using BookmasterServer.Model;

namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public sealed class BookHistoryItem
    {
        public readonly string customer;
        public readonly string dateOfIssue;
        public readonly string? returnDate;
        public readonly bool isLate;

        public BookHistoryItem(Issue issue)
        {
            customer = issue.Customer.Name;
            dateOfIssue = issue.DateOfIssue.ToString("yyyy-MM-dd");
            returnDate = issue.ReturnDate?.ToString("yyyy-MM-dd");
            isLate = issue.ReturnDate != null && issue.ReturnDate > issue.ReturnUntil;
        }
    }
}
