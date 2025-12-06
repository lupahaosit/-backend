using BookmasterServer.Config;
using BookmasterServer.DTO.Request;
using BookmasterServer.DTO.Response;
using BookmasterServer.Model;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookmasterServer.Controller
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController(ICustomerService customerService) : ControllerBase
    {
        private readonly ICustomerService _customerService = customerService;

        // Поиск клиентов по критериям
        // GET /api/customers?id=&name=
        // Пример запроса: GET /api/customers?name=kenneth
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<Customer>>> GetCustomers(
            [FromQuery] string id = "",
            [FromQuery] string name = "")
        {
            SearchCustomersRequest searchCustomersRequest = new(id, name);

            var customers = await _customerService.SearchCustomers(searchCustomersRequest);

            return Ok(customers); // Список клиентов 
        }

        // Получить полные данные о клиенте
        // GET /api/customers/{id}
        // Пример запроса: GET /api/customers/C1005
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Customer>> GetCustomerById(
            [FromRoute] string id)
        {
            try
            {
                var customer = await _customerService.GetCustomerById(id);

                return Ok(customer); // Полная информация о клиенте
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
        }

        // Создать нового клиента
        // POST /api/customers
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Customer>> CreateCustomer(
            [FromBody] CreateCustomerRequest createCustomerRequest)
        {
            try
            {
                var createdCustomer = await _customerService.CreateCustomer(createCustomerRequest);

                return CreatedAtAction(nameof(GetCustomerById), new { id = createdCustomer.Id }, createdCustomer); // Клиент создан
            }
            catch (ConflictServiceException exception)
            {
                return Conflict(new ErrorResponse(exception.Message));
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные данные клиента");
                return BadRequest(ModelState);
            }
        }

        // Обновить данные клиента
        // PUT /api/customers/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<Customer>> UpdateCustomer(
            [FromRoute] string id,
            [FromBody] UpdateCustomerRequest updateCustomerRequest)
        {
            try
            {
                var updatedCustomer = await _customerService.UpdateCustomer(id, updateCustomerRequest);

                return Ok(updatedCustomer); // Данные клиента обновлены
            }
            catch (NotFoundServiceException exception)
            {
                return NotFound(new ErrorResponse(exception.Message));
            }
            catch (ValidationServiceException exception)
            {
                ModelState.AddModelError(exception.Parameter, exception.Message);
                ModelState.AddModelError("", "Некорректные данные клиента");
                return BadRequest(ModelState);
            }
        }
    }
}
