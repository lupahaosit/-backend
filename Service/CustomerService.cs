using BookmasterServer.DTO.Request;
using BookmasterServer.Model;
using BookmasterServer.Filter;
using BookmasterServer.Repository;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using BookmasterServer.Config;

namespace BookmasterServer.Service
{
    public class CustomerService(ICustomerRepository customerRepository) : IDisposable, ICustomerService
    {
        private readonly ICustomerRepository _customerRepository = customerRepository;

        public void Dispose() { }

        public async Task<List<Customer>> SearchCustomers(SearchCustomersRequest searchCustomersRequest)
        {
            var customerFilter = new CustomerFilter(searchCustomersRequest.id, searchCustomersRequest.name);

            var customers = await _customerRepository.GetCustomersByFilter(customerFilter);

            return await customers.ToListAsync();
        }

        public async Task<Customer> GetCustomerById(string id)
        {
            var customer = await _customerRepository.GetCustomerById(id) ?? throw new NotFoundServiceException($"Клиент с идентификатором {id} не найден");

            return customer;
        }

        public async Task<Customer?> CreateCustomer(CreateCustomerRequest createCustomerRequest)
        {
            ValidateCustomerRequest((CustomerRequest)createCustomerRequest);

            var lastIdNum = await _customerRepository.GetLastCustomerIdNum();

            var customer = new Customer
            {
                Id = $"C{lastIdNum + 1}",
                Name = createCustomerRequest.name,
                Address = createCustomerRequest.address,
                Zip = createCustomerRequest.zip,
                City = createCustomerRequest.city,
                Phone = createCustomerRequest.phone,
                Email = createCustomerRequest.email
            };

            var createdCustomer = await _customerRepository.AddCustomer(customer);

            return createdCustomer ?? throw new ConflictServiceException("Клиент с таким идентификатором уже создан");
        }

        public async Task<Customer> UpdateCustomer(string id, UpdateCustomerRequest updateCustomerRequest)
        {
            ValidateCustomerRequest((CustomerRequest)updateCustomerRequest);

            var customer = await _customerRepository.GetCustomerById(id) ?? throw new NotFoundServiceException($"Клиент с идентификатором {id} не найден");

            customer.Name = updateCustomerRequest.name;
            customer.Address = updateCustomerRequest.address;
            customer.Zip = updateCustomerRequest.zip;
            customer.City = updateCustomerRequest.city;
            customer.Phone = updateCustomerRequest.phone;
            customer.Email = updateCustomerRequest.email;

            var updatedCustomer = await _customerRepository.UpdateCustomer(customer);

            return updatedCustomer;
        }

        private static readonly Regex ZipRegex = new(@"^[0-9]{4,10}$");
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex PhoneRegex = new(@"^[0-9+()\s-]{5,20}$");

        private static void ValidateCustomerRequest(CustomerRequest customerRequest)
        {
            if (string.IsNullOrWhiteSpace(customerRequest.name))
                throw new ValidationServiceException("Требуется ввести имя клиента", "name");

            if (string.IsNullOrWhiteSpace(customerRequest.address))
                throw new ValidationServiceException("Требуется ввести адрес клиента", "address");

            if (string.IsNullOrWhiteSpace(customerRequest.zip))
                throw new ValidationServiceException("Требуется ввести почтовый индекс клиента", "zip");

            if (string.IsNullOrWhiteSpace(customerRequest.city))
                throw new ValidationServiceException("Требуется ввести город клиента", "city");

            if (!string.IsNullOrWhiteSpace(customerRequest.zip) && !ZipRegex.IsMatch(customerRequest.zip))
                throw new ValidationServiceException("Некорректный почтовый индекс клиента", "zip");

            if (!string.IsNullOrWhiteSpace(customerRequest.phone) && !PhoneRegex.IsMatch(customerRequest.phone))
                throw new ValidationServiceException("Некорректный номер телефона клиента", "phone");

            if (!string.IsNullOrWhiteSpace(customerRequest.email) && !EmailRegex.IsMatch(customerRequest.email))
                throw new ValidationServiceException("Некорректный адрес электронной почты клиента", "email");
        }
    }
}
