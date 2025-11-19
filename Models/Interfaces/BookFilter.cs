namespace BookmasterServer.Models.Interfaces
{
    public sealed class BookFilter
    {
        public readonly string title;
        public readonly string author;
        public readonly string subject;
        //public readonly List<string> authors;
        //public readonly List<string> subjects;

        public BookFilter(string title, string author, string subject)
        {
            this.title = title;
            this.author = author;
            this.subject = subject;
            //this.authors = authors.Split(" И ").ToList();
            //this.subjects = subjects.Split(" И ").ToList();
        }
    }
}