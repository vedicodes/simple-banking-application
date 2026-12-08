using AccountManagement.DTOs;

namespace AccountManagement.Services
{
    public interface IAccountService
    {
        Task<AccountDetailResponse> CreateAccountAsync(Guid customerId);
        Task<bool> DepositMoneyAsync(Guid customerId, decimal amount);
        Task<bool> WithdrawMoneyAsync(Guid customerId, decimal amount);
        Task<AccountDetailResponse?> GetAccountByCustomerIdAsync(Guid customerId);
        Task<bool> DeleteAccountByCustomerIdAsync(Guid customerId);
    }
}
