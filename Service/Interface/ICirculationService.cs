using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;

namespace BookmasterServer.Service
{
    public interface ICirculationService
    {
        public Task<List<CurrentIssuesResponse>> GetCurrentIssuesByCustomerId(string customerId);

        public Task<List<IssuesHistoryResponse>> GetIssuesHistoryByCustomerId(string customerId);

        public Task<IsIssuedResponse> BookIsIssuedByCustomer(string bookId, string customerId);

        public Task<Issue?> IssueBookByCustomer(IssueRequest issueRequest);

        public Task<Issue?> ReturnBookByCustomer(IssueRequest issueRequest);

        public Task<Issue?> RenewIssue(IssueByIdRequest issueByIdRequest);
    }
}
