using AccountManagement.Entities;

namespace AccountManagement.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly Dictionary<Guid, Account> _accounts = new();

        public Task<bool> AddAsync(Account account) => Task.FromResult(_accounts.TryAdd(account.Id, account));

        public Task<Account?> GetByIdAsync(Guid id) => Task.FromResult(_accounts.GetValueOrDefault(id));

        public Task<Account?> GetByCustomerIdAsync(Guid customerId) => Task.FromResult(_accounts.Values.SingleOrDefault(acc => acc.CustomerId == customerId));

        public Task<bool> UpdateAsync(Account account)
        {
            if (!_accounts.ContainsKey(account.Id))
                return Task.FromResult(false);

            _accounts[account.Id] = account;
            
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(Guid id) => Task.FromResult(_accounts.Remove(id, out _));
    }
}
