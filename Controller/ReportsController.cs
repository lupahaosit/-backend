using BookmasterServer.Config;
using BookmasterServer.DTO.Response;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controller
{
    [Route("api/reports")]
    [ApiController]
    public class ReportsController(IReportsService reportsService) : ControllerBase
    {
        private readonly IReportsService _reportsService = reportsService;

        [HttpGet("reminders")]
        [Authorize]
        public async Task<ActionResult<List<ReminderItem>>> GetReminders()
        {
            var reminders = await _reportsService.GetReminders(DateTime.Today);

            return Ok(reminders);
        }

        [HttpGet("books/{bookId}/history")]
        [Authorize]
        public async Task<ActionResult<List<BookHistoryItem>>> GetBookHistory([FromRoute] string bookId)
        {
            try
            {
                var history = await _reportsService.GetBookHistory(bookId);

                return Ok(history);
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }
    }
}
