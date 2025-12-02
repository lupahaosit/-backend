using BookmasterServer.DTO.Response;

namespace BookmasterServer.Service
{
    public interface IReportsService : IDisposable
    {
        Task<List<ReminderItem>> GetReminders(DateTime today);

        Task<List<BookHistoryItem>> GetBookHistory(string bookId);
    }
}
