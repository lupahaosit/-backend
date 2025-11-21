using BookmasterServer.Model;
using BookmasterServer.Model.Interface;

namespace BookmasterServer.Repository
{
    public interface ICustomerRepository
    {
        public Task<IQueryable<Customer>> GetCustomersByFilter(CustomerFilter customerFilter);

        public Task<Customer?> GetCustomerById(string id);

        public Task<int> GetLastCustomerIdNum();

        public Task<Customer?> AddCustomer(Customer customer);

        public Task<Customer> UpdateCustomer(Customer customer);
    }
}
