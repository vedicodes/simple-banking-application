using AccountManagement.Entities;

namespace AccountManagement.Repositories
{
    public interface IAccountRepository
    {
        Task<bool> AddAsync(Account account);
        Task<Account?> GetByIdAsync(Guid id);
        Task<Account?> GetByCustomerIdAsync(Guid customerId);
        Task<bool> UpdateAsync(Account account);
        Task<bool> DeleteAsync(Guid id);
    }
}
