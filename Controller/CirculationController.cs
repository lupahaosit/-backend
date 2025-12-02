using BookmasterServer.Config;
using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;

namespace BookmasterServer.Controller
{
    [Route("api/issues")]
    [ApiController]
    public class CirculationController(ICirculationService circulationService) : ControllerBase
    {
        private readonly ICirculationService _circulationService = circulationService;

        // Получить текущие взятые книги по клиенту
        // GET /api/issues/current/{customerId}
        // Пример запроса: GET /api/issues/current/{C1001}
        [HttpGet("current/{customerId}")]
        [Authorize]
        public async Task<ActionResult<List<CurrentIssuesResponse>>> GetCurrentIssuesByCustomerId(
            [FromRoute] string customerId)
        {
            try
            {
                var customerCurrentIssues = await _circulationService.GetCurrentIssuesByCustomerId(customerId);

                return Ok(customerCurrentIssues); // Информация о текущих выдачах книг клиенту
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Получить историю взятых книг клиентом
        // GET /api/issues/history/{customerId}
        // Пример запроса: GET /api/issues/history/{C1001}
        [HttpGet("history/{customerId}")]
        [Authorize]
        public async Task<ActionResult<List<IssuesHistoryResponse>>> GetIssuesHistoryByCustomerId(
            [FromRoute] string customerId)
        {
            try
            {
                var customersIssuesHistory = await _circulationService.GetIssuesHistoryByCustomerId(customerId);

                return Ok(customersIssuesHistory); // Информация о всех выдачах книг клиенту
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Проверить, взята ли в данный момент книга клиентом
        // GET /api/issues/check/{bookId}/{customerId}
        // Пример запроса: GET /api/issues/check/1/C1001
        [HttpGet("check/{bookId}/{customerId}")]
        [Authorize]
        public async Task<ActionResult<IsIssuedResponse>> BookIsIssuedByCustomer(
            [FromRoute] string bookId,
            [FromRoute] string customerId)
        {
            try
            {
                var bookIsIssuedByCustomer = await _circulationService.BookIsIssuedByCustomer(bookId, customerId);

                return Ok(bookIsIssuedByCustomer); // Флаг выдачи
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Создать новую выдачу книги клиенту
        // POST /api/issues
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Issue?>> IssueBookByCustomer(
            [FromBody] IssueRequest issueRequest)
        {
            try
            {
                var createdIssue = await _circulationService.IssueBookByCustomer(issueRequest);

                return StatusCode(201, createdIssue); // Выдача книги клиенту создана

                //return CreatedAtAction(nameof(IssueBookByCustomer), new { id = createdCustomer.Id }, createdCustomer); // 
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные данные клиента");
                return BadRequest(ModelState);
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
            catch (AlreadyIssuedServiceException exception)
            {
                ModelState.AddModelError("", exception.Message);
                return BadRequest(ModelState);
            }
            catch (ExceededLimitServiceException exception)
            {
                return Conflict(new ErrorResponse(exception.Message));
            }
        }

        // Закрыть выдачу книги клиенту
        // POST /api/issues/return
        [HttpPost("return")]
        [Authorize]
        public async Task<ActionResult<Issue>> ReturnBookByCustomer(
            [FromBody] IssueRequest issueRequest)
        {
            try
            {
                var closedIssue = await _circulationService.ReturnBookByCustomer(issueRequest);

                return Ok(closedIssue); // Выдача книги клиенту закрыта
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные данные");
                return BadRequest(ModelState);
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
            catch (NotIssuedServiceException exception)
            {
                ModelState.AddModelError("", exception.Message);
                return BadRequest(ModelState);
            }
            catch (IssuedByAnotherCustomerServiceException exception)
            {
                ModelState.AddModelError("", exception.Message);
                return BadRequest(ModelState);
            }
        }

        // Продлить выдачу книги клиенту
        // POST /api/issues/renew
        [HttpPost("renew")]
        [Authorize]
        public async Task<ActionResult<Issue>> RenewIssue(
            [FromBody] IssueByIdRequest issueByIdRequest)
        {
            try
            {
                var extendedIssue = await _circulationService.RenewIssue(issueByIdRequest);

                return Ok(extendedIssue); // Выдача книги клиенту продлена
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
            catch (AlreadyNotIssuedServiceException exception)
            {
                ModelState.AddModelError("", exception.Message);
                return BadRequest(ModelState);
            }
            catch (ExceededLimitServiceException exception)
            {
                return Conflict(new ErrorResponse(exception.Message));
            }
        }
    }
}
