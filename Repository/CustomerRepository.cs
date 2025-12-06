using BookmasterServer.Database;
using BookmasterServer.DTO.Filter;
using BookmasterServer.Model;
using Microsoft.EntityFrameworkCore;

namespace BookmasterServer.Repository
{
    public class CustomerRepository(BookmasterServerSQLDBContext bookmasterServerContext) : ICustomerRepository
    {
        private readonly BookmasterServerSQLDBContext _bookmasterServerContext = bookmasterServerContext;

        public async Task<IQueryable<Customer>> GetCustomersByFilter(CustomerFilter customerFilter)
        {
            var customers = _bookmasterServerContext.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(customerFilter.id))
                customers = customers.Where(customer => customer.Id.Contains(customerFilter.id));

            if (!string.IsNullOrWhiteSpace(customerFilter.name))
                customers = customers.Where(customer => customer.Name.Contains(customerFilter.name));

            customers = customers.OrderBy(customer => customer.Name);

            return customers;
        }

        public async Task<Customer?> GetCustomerById(string id)
        {
            var customers = _bookmasterServerContext.Customers.AsQueryable();

            var customer = await customers.FirstOrDefaultAsync(customer => customer.Id == id);

            return customer;
        }

        public async Task<int> GetLastCustomerIdNum()
        {
            var customers = _bookmasterServerContext.Customers.AsQueryable();

            var existIdsNums = await customers
                .Select(customer => customer.Id)
                .Where(id => id.Length > 4 && id.StartsWith("C"))
                .ToListAsync();

            var maxIdNum = existIdsNums
                .Select(id =>
                {
                    return int.TryParse(id.Substring(1), out var number) ? number : -1;
                })
                .Where(number => number > 1000)
                .DefaultIfEmpty(1000)
                .Max();

            return maxIdNum;
        }

        public async Task<Customer?> AddCustomer(Customer customer)
        {
            var customers = _bookmasterServerContext.Customers.AsQueryable();

            var isCustomerExists = await customers.AnyAsync(_customer => _customer.Id == customer.Id);

            if (isCustomerExists)
                return null;

            _bookmasterServerContext.Customers.Add(customer);
            await _bookmasterServerContext.SaveChangesAsync();

            return customer;
        }

        public async Task<Customer> UpdateCustomer(Customer customer)
        {
            _bookmasterServerContext.Customers.Update(customer);
            await _bookmasterServerContext.SaveChangesAsync();

            return customer;
        }
    }
}
