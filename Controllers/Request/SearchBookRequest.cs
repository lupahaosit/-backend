namespace BookmasterServer.Controllers.Request
{
    public class SearchBookRequest
    {
        public string title;
        public string authors;
        public string subjects;
        public int page;
        public int pageSize;

        public SearchBookRequest(string title, string authors, string subjects, int page, int pageSize)
        {
            this.title = title;
            this.authors = authors;
            this.subjects = subjects;
            this.page = page;
            this.pageSize = pageSize;
        }
        
    }
}