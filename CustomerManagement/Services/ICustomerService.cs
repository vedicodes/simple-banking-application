using CustomerManagement.DTOs;

namespace CustomerManagement.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest createCustomer);
        Task<IEnumerable<CustomerResponse>> GetAllCustomersAsync();
        Task<CustomerResponse?> GetCustomerByIdAsync(Guid id);
        Task<bool> UpdateCustomerAsync(Guid id, UpdateCustomerRequest updateCustomer);
        Task<bool> DeleteCustomerAsync(Guid id);
    }
}