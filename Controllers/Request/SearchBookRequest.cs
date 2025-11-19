using BookmasterServer.Models;
using System.Drawing.Printing;

namespace BookmasterServer.Controllers.Request
{

    public class SearchBookRequest(string title, string author, string subject, int pageSize, int page)
    {
        public string title = title.Trim();
        public string author = author.Trim();
        public string subject = subject.Trim();
        public int pageSize = pageSize;
        public int page = page;
    }
}