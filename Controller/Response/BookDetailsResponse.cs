using BookmasterServer.Model;
using Newtonsoft.Json;


namespace BookmasterServer.Controller.Response
{
    [Serializable]
    public sealed class BookDetailsResponse(Book book)
    {
        public readonly string id = book.Id;
        public readonly string title = book.Title;
        public readonly string? subtitle = book.Subtitle;
        public readonly string? firstPublishDate = book.FirstPublishDate;
        public readonly string? description = book.Description;
        [JsonProperty("authors")]
        public readonly List<AuthorCropped> authorsCropped = book.Authors.Select(author => new AuthorCropped(author.Id, author.Name)).ToList();
        [JsonProperty("subjects")]
        public List<string> bookSubjectsList = book.BookSubjects.Select(bookSubject => bookSubject.Subject).ToList();

        public sealed class AuthorCropped(string id, string name)
        {
            public readonly string id = id;
            public readonly string name = name;
        }
    }
}