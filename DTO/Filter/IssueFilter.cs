namespace BookmasterServer.DTO.Filter
{
    public sealed class IssueFilter
    {
        public readonly string? customerId;
        public readonly string? bookId;
        public readonly bool? isOpen = false;
        public readonly DateTime? returnUntilBefore;

        public IssueFilter(string customerId)
        {
            this.customerId = customerId;
        }

        public IssueFilter(string customerId, bool isOpen) : this(customerId)
        {
            this.isOpen = isOpen;
        }

        public IssueFilter(string? customerId, string? bookId, bool? isOpen, DateTime? returnUntilBefore)
        {
            this.customerId = customerId;
            this.bookId = bookId;
            this.isOpen = isOpen;
            this.returnUntilBefore = returnUntilBefore;
        }
    }
}
