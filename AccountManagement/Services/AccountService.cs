using AccountManagement.Clients;
using AccountManagement.DTOs;
using AccountManagement.Entities;
using AccountManagement.Repositories;

namespace AccountManagement.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerServiceClient _customerServiceClient;

        public AccountService(IAccountRepository accountRepository, ICustomerServiceClient customerServiceClient)
        {
            _accountRepository = accountRepository;
            _customerServiceClient = customerServiceClient;
        }

        public async Task<AccountDetailResponse> CreateAccountAsync(Guid customerId)
        {
            var customer = await _customerServiceClient.GetCustomerByIdAsync(customerId);
            if (customer == null)
                throw new ArgumentException("Customer does not exist.");

            var account = new Account 
            {
                Balance = 0,
                CustomerId = customerId,
                Id = Guid.CreateVersion7()
            };

            await _accountRepository.AddAsync(account);

            return new AccountDetailResponse 
            {
                Balance = 0,
                Email = customer.Email,
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Id = account.Id
            };
        }

        public async Task<bool> DepositMoneyAsync(Guid customerId, decimal amount)
        {
            var customer = await _customerServiceClient.GetCustomerByIdAsync(customerId);
            if (customer == null)
                throw new ArgumentException("Customer does not exist.");

            var account = await _accountRepository.GetByCustomerIdAsync(customerId);
            if (account == null)
                return false;

            account.Balance += amount;

            return await _accountRepository.UpdateAsync(account);
        }

        public async Task<bool> WithdrawMoneyAsync(Guid customerId, decimal amount)
        {
            var customer = await _customerServiceClient.GetCustomerByIdAsync(customerId);
            if (customer == null)
                throw new ArgumentException("Customer does not exist.");

            var account = await _accountRepository.GetByCustomerIdAsync(customerId);
            if (account == null)
                return false;

            account.Balance -= amount;

            return await _accountRepository.UpdateAsync(account);
        }

        public async Task<AccountDetailResponse?> GetAccountByCustomerIdAsync(Guid customerId)
        {
            var customer = await _customerServiceClient.GetCustomerByIdAsync(customerId);
            if (customer == null)
                throw new ArgumentException("Customer does not exist.");

            var account = await _accountRepository.GetByCustomerIdAsync(customerId);
            if (account == null)
                return null;

            return new AccountDetailResponse
            {
                Balance = account.Balance,
                Email = customer.Email,
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Id = account.Id,
            };
        }

        public async Task<bool> DeleteAccountByCustomerIdAsync(Guid customerId)
        {
            var account = await _accountRepository.GetByCustomerIdAsync(customerId);
            if (account == null)
                return false;

            return await _accountRepository.DeleteAsync(account.Id);
        }
    }
}
