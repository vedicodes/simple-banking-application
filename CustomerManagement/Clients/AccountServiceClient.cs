namespace CustomerManagement.Clients
{
    public class AccountServiceClient : IAccountServiceClient
    {
        private readonly HttpClient _httpClient;

        public AccountServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task DeleteCustomerAccountByIdAsync(Guid customerId)
        {
            var response = await _httpClient.DeleteAsync($"/api/Account/{customerId}");
            // Treat 404 as a valid outcome (never existed)
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return;

            // Passes for 204 NoContent
            response.EnsureSuccessStatusCode();
        }
    }
}
