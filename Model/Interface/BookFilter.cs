namespace BookmasterServer.Model.Interface
{
    public sealed class BookFilter(string title, string author, string subject)
    {
        public readonly string title = title;
        public readonly string author = author;
        public readonly string subject = subject;
    }
}