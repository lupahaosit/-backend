using BookmasterServer.Model;

namespace BookmasterServer.DTO.Response
{
    [Serializable]
    public sealed class ReminderItem
    {
        public readonly string title;
        public readonly string customer;
        public readonly string dateOfIssue;
        public readonly string returnUntil;

        public ReminderItem(Issue issue)
        {
            title = issue.Book.Title;
            customer = issue.Customer.Name;
            dateOfIssue = issue.DateOfIssue.ToString("yyyy-MM-dd");
            returnUntil = issue.ReturnUntil.ToString("yyyy-MM-dd");
        }
    }
}
