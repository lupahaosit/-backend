using BookmasterServer.Data;
using BookmasterServer.Filter;
using BookmasterServer.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BookmasterServer.Repository
{
    public class IssueRepository(BookmasterServerContext bookmasterServerContext) : IIssueRepository
    {
        private readonly BookmasterServerContext _bookmasterServerContext = bookmasterServerContext;

        public async Task<IQueryable<Issue>> GetIssuesByFilter(IssueFilter issueFilter)
        {
            var issues = _bookmasterServerContext.Issues.Include(issue => issue.Book).Include(issue => issue.Customer).AsQueryable();

            if (!string.IsNullOrWhiteSpace(issueFilter.customerId))
                issues = issues.Where(issue => issue.CustomerId == issueFilter.customerId);

            if (!string.IsNullOrWhiteSpace(issueFilter.bookId))
                issues = issues.Where(issue => issue.BookId == issueFilter.bookId);

            if (issueFilter.isOpen.HasValue)
            {
                issues = issueFilter.isOpen.Value
                    ? issues.Where(issue => issue.ReturnDate == null)
                    : issues.Where(issue => issue.ReturnDate != null);
            }

            if (issueFilter.returnUntilBefore.HasValue)
                issues = issues.Where(issue => issue.ReturnUntil < issueFilter.returnUntilBefore.Value);

            return issues;
        }

        public async Task<Issue?> GetIssueById(string id)
        {
            var issues = _bookmasterServerContext.Issues.Include(issue => issue.Book).Include(issue => issue.Customer).AsQueryable();

            var issue = await issues.FirstOrDefaultAsync(issue => issue.Id == id);

            return issue;
        }

        public async Task<Issue?> GetOpenedIssueByCustomerAndBookId(string bookId, string customerId)
        {
            var issues = _bookmasterServerContext.Issues.Include(issue => issue.Book).Include(issue => issue.Customer).AsQueryable();

            var issue = await issues.FirstOrDefaultAsync(issue => issue.BookId == bookId && issue.CustomerId == customerId && issue.ReturnDate == null);

            return issue;
        }

        public async Task<bool> BookIsIssuedByCustomer(string bookId)
        {
            var issues = _bookmasterServerContext.Issues.Include(issue => issue.Book).Include(issue => issue.Customer).AsQueryable();

            var issue = await issues.FirstOrDefaultAsync(issue => issue.BookId == bookId && issue.ReturnDate == null);

            if (issue == null)
                return false;

            return true;
        }

        public async Task<bool> BookIsIssuedByCustomer(string bookId, string customerId = "")
        {
            var issues = _bookmasterServerContext.Issues.Include(issue => issue.Book).Include(issue => issue.Customer).AsQueryable();

            var issuesMatch = issues.Where(issue => issue.BookId == bookId && issue.ReturnDate == null);

            if (!customerId.IsNullOrEmpty())
                issuesMatch = issuesMatch.Where(issue => issue.CustomerId == customerId);

            var issue = await issuesMatch.FirstOrDefaultAsync();

            if (issue == null)
                return false;

            return true;
        }

        public async Task<Issue> AddIssue(Issue issue)
        {
            _bookmasterServerContext.Issues.Add(issue);
            await _bookmasterServerContext.SaveChangesAsync();

            return issue;
        }

        
        public async Task<Issue> UpdateIssue(Issue issue)
        {
            _bookmasterServerContext.Issues.Update(issue);
            await _bookmasterServerContext.SaveChangesAsync();

            return issue;
        }
    }
}
