using BookmasterServer.Config;
using BookmasterServer.DTO.Filter;
using BookmasterServer.DTO.Response;
using BookmasterServer.Repository;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Service
{
    public class ReportsService(IIssueRepository issueRepository, IBookRepository bookRepository) : IDisposable, IReportsService
    {
        private readonly IIssueRepository _issueRepository = issueRepository;
        private readonly IBookRepository _bookRepository = bookRepository;

        public void Dispose() { }

        public async Task<List<ReminderItem>> GetReminders(DateTime today)
        {
            var issueFilter = new IssueFilter(null, null, true, today);

            var issues = await _issueRepository.GetIssuesByFilter(issueFilter);

            var reminders = await issues
                .OrderBy(issue => issue.ReturnUntil)
                .Select(issue => new ReminderItem(issue))
                .ToListAsync();

            return reminders;
        }

        public async Task<List<BookHistoryItem>> GetBookHistory(string bookId)
        {
            var book = await _bookRepository.GetBookById(bookId) ?? throw new NotFoundServiceException($"Книга с идентификатором {bookId} не найдена");

            var issueFilter = new IssueFilter(null, book.Id, null, null);

            var issues = await _issueRepository.GetIssuesByFilter(issueFilter);

            var bookHistory = await issues
                .OrderByDescending(issue => issue.DateOfIssue)
                .Select(issue => new BookHistoryItem(issue))
                .ToListAsync();

            return bookHistory;
        }
    }
}
