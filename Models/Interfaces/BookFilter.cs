namespace BookmasterServer.Models.Interfaces
{
    public sealed class BookFilter
    {
        public readonly string title;
        public readonly List<string> authors;
        public readonly List<string> subjects;

        public BookFilter(string title, string authors, string subjects)
        {
            this.title = title;
            this.authors = authors.Split(" И ").ToList();
            this.subjects = subjects.Split(" И ").ToList();
        }
    }
}