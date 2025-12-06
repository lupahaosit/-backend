using BookmasterServer.DTO.Request;
using BookmasterServer.Model;

namespace BookmasterServer.Service
{
    public interface ICustomerService
    {
        public Task<List<Customer>> SearchCustomers(SearchCustomersRequest searchCustomersRequest);

        public Task<Customer> GetCustomerById(string id);

        public Task<Customer?> CreateCustomer(CreateCustomerRequest createCustomerRequest);

        public Task<Customer> UpdateCustomer(string id, UpdateCustomerRequest updateCustomerRequest);

        public void ValidateCustomerRequest(CustomerRequest customerRequest);
    }
}
