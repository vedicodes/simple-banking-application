using AccountManagement.DTOs;

namespace AccountManagement.Clients
{
    public interface ICustomerServiceClient
    {
        Task<CustomerDetailResponse?> GetCustomerByIdAsync(Guid customerId);
    }
}
