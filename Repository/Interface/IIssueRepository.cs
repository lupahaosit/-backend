using BookmasterServer.DTO.Filter;
using BookmasterServer.Model;

namespace BookmasterServer.Repository
{
    public interface IIssueRepository
    {
        public Task<IQueryable<Issue>> GetIssuesByFilter(IssueFilter issueFilter);

        public Task<Issue?> GetIssueById(string id);

        public Task<Issue?> GetOpenedIssueByBookId(string bookId);

        public Task<Issue?> GetOpenedIssueByCustomerAndBookId(string bookId, string customerId);

        //public Task<bool> BookIsIssuedByCustomer(string bookId);

        //public Task<bool> BookIsIssuedByCustomer(string bookId, string customerId="");

        public Task<Issue> AddIssue(Issue issue);

        public Task<Issue> UpdateIssue(Issue issue);
    }
}
