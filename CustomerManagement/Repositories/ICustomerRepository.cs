using CustomerManagement.Entities;

namespace CustomerManagement.Repositories
{
    public interface ICustomerRepository
    {
        Task<bool> AddAsync(Customer customer);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(Customer customer);
        Task<bool> DeleteAsync(Guid id);
    }
}