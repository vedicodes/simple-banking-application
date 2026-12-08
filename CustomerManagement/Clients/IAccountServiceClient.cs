namespace CustomerManagement.Clients
{
    public interface IAccountServiceClient
    {
        Task DeleteCustomerAccountByIdAsync(Guid customerId);
    }
}
