namespace BookmasterServer.Filter
{
    public sealed class IssueFilter
    {
        public readonly string? customerId;
        public readonly bool isOpen = false;

        public IssueFilter(string customerId)
        {
            this.customerId = customerId;
        }

        public IssueFilter(string customerId, bool isOpen) : this(customerId)
        {
            this.isOpen = isOpen;
        }
    }
}