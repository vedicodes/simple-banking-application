using CustomerManagement.Entities;

namespace CustomerManagement.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly Dictionary<Guid, Customer> _customers = new();

        public Task<bool> AddAsync(Customer customer) => Task.FromResult(_customers.TryAdd(customer.Id, customer));

        public Task<IEnumerable<Customer>> GetAllAsync() => Task.FromResult<IEnumerable<Customer>>(_customers.Values.ToArray());

        public Task<Customer?> GetByIdAsync(Guid id) => Task.FromResult(_customers.GetValueOrDefault(id));

        public Task<bool> UpdateAsync(Customer customer)
        {
            if (!_customers.ContainsKey(customer.Id))
                return Task.FromResult(false);
            
            _customers[customer.Id] = customer;
            
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(Guid id) => Task.FromResult(_customers.Remove(id, out _));
    }
}