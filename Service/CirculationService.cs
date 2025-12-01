using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;
using BookmasterServer.Filter;
using BookmasterServer.Repository;
using BookmasterServer.Config;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace BookmasterServer.Service
{
    public class CirculationService(IIssueRepository issueRepository, IBookRepository bookRepository, ICatalogService catalogService, ICustomerService customerService) : IDisposable, ICirculationService
    {
        private readonly IIssueRepository _issueRepository = issueRepository;
        public readonly IBookRepository _bookRepository = bookRepository;

        private readonly ICatalogService _catalogService = catalogService;
        private readonly ICustomerService _customerService = customerService;

        public void Dispose() { }

        public async Task<List<CurrentIssuesResponse>> GetCurrentIssuesByCustomerId(string customerId)
        {
            await _customerService.GetCustomerById(customerId);

            var issueFilter = new IssueFilter(customerId, true);

            var customerCurrentIssues = await _issueRepository.GetIssuesByFilter(issueFilter);

            customerCurrentIssues = customerCurrentIssues.OrderBy(issue => issue.ReturnUntil);

            var currentIssuesResponse = await customerCurrentIssues.Select(issue => new CurrentIssuesResponse(issue)).ToListAsync();

            return currentIssuesResponse;
        }

        public async Task<List<IssuesHistoryResponse>> GetIssuesHistoryByCustomerId(string customerId)
        {
            await _customerService.GetCustomerById(customerId);

            var issueFilter = new IssueFilter(customerId);

            var customersIssuesHistory = await _issueRepository.GetIssuesByFilter(issueFilter);

            customersIssuesHistory = customersIssuesHistory.OrderByDescending(issue => issue.ReturnDate);

            var issuesHistoryResponse = await customersIssuesHistory.Select(issue => new IssuesHistoryResponse(issue)).ToListAsync();

            return issuesHistoryResponse;
        }

        public async Task<IsIssuedResponse> BookIsIssuedByCustomer(string bookId, string customerId)
        {
            await _catalogService.GetBookById(bookId);
            await _customerService.GetCustomerById(customerId);

            //var bookIsIssuedByCustomer = await _issueRepository.BookIsIssuedByCustomer(bookId, customerId);

            var issue = await _issueRepository.GetOpenedIssueByBookId(bookId);

            var isIssued = (issue != null);

            var byCustomer = (isIssued && issue?.CustomerId == customerId);

            var isIssuedResponse = new IsIssuedResponse(isIssued, byCustomer);

            return isIssuedResponse;
        }

        public async Task<Issue?> IssueBookByCustomer(IssueRequest issueRequest)
        {
            if (string.IsNullOrWhiteSpace(issueRequest.customerId))
                throw new ValidationServiceException("Требуется ввести идентификатор клиента", "customerId");

            if (string.IsNullOrWhiteSpace(issueRequest.bookId))
                throw new ValidationServiceException("Требуется ввести идентификатор книги", "bookId");

            var customer = await _customerService.GetCustomerById(issueRequest.customerId);

            var book = await _bookRepository.GetBookById(issueRequest.bookId) ?? throw new NotFoundServiceException($"Книга с идентификатором {issueRequest.bookId} не найдена");

            if (await _issueRepository.GetOpenedIssueByBookId(issueRequest.bookId) != null)
                throw new AlreadyIssuedServiceException($"Книга с идентификатором {issueRequest.bookId} уже выдана");

            await _customerService.GetCustomerById(issueRequest.customerId);

            var issueFilter = new IssueFilter(issueRequest.customerId, true);

            var customerCurrentIssuesCount = await _issueRepository.GetIssuesByFilter(issueFilter).Result.CountAsync();

            if (customerCurrentIssuesCount >= 5)
                throw new ExceededLimitServiceException($"Превышен лимит: максимум 5 открытых выдач");

            var issue = new Issue
            {
                Customer = customer,
                CustomerId = customer.Id,
                Book = book,
                BookId = book.Id,
                DateOfIssue = DateTime.Now,
                ReturnUntil = DateTime.Now.AddDays(21),
            };

            var createdIssue = await _issueRepository.AddIssue(issue);

            return createdIssue;
        }

        public async Task<Issue?> ReturnBookByCustomer(IssueRequest issueRequest)
        {

            if (string.IsNullOrWhiteSpace(issueRequest.customerId))
                throw new ValidationServiceException("Требуется ввести идентификатор клиента", "customerId");

            if (string.IsNullOrWhiteSpace(issueRequest.bookId))
                throw new ValidationServiceException("Требуется ввести идентификатор книги", "bookId");

            await _catalogService.GetBookById(issueRequest.bookId);
            await _customerService.GetCustomerById(issueRequest.customerId);

            if (await _issueRepository.GetOpenedIssueByBookId(issueRequest.bookId) == null)
                throw new NotIssuedServiceException($"Книга с идентификатором {issueRequest.bookId} ещё не выдана");

            var issue = await _issueRepository.GetOpenedIssueByCustomerAndBookId(issueRequest.bookId, issueRequest.customerId) ?? throw new IssuedByAnotherCustomerServiceException($"Книга с идентификатором {issueRequest.bookId} выдана другому клиенту");

            issue.ReturnDate = DateTime.Now;

            var closedIssue = await _issueRepository.UpdateIssue(issue);

            return closedIssue;
        }

        public async Task<Issue?> RenewIssue(IssueByIdRequest issueByIdRequest)
        {
            var issue = await _issueRepository.GetIssueById(issueByIdRequest.issueId) ?? throw new NotFoundServiceException($"Выдача книги с идентификатором {issueByIdRequest.issueId} не найдена");

            if (issue.ReturnDate != null)
                throw new AlreadyNotIssuedServiceException($"Выдача книги с идентификатором {issue.Id} уже закрыта");

            if (issue.RenewCount >= 1)
                throw new ExceededLimitServiceException($"Превышен лимит: максимум 1 продление выдачи");

            issue.ReturnUntil = issue.ReturnUntil.AddDays(7);
            issue.RenewCount++;

            var extendedIssue = await _issueRepository.UpdateIssue(issue);

            return extendedIssue;
        }
    }
}
