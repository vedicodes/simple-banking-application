using AccountManagement.DTOs;

namespace AccountManagement.Clients
{
    public sealed class CustomerServiceClient : ICustomerServiceClient
    {
        private readonly HttpClient _httpClient;

        public CustomerServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CustomerDetailResponse?> GetCustomerByIdAsync(Guid customerId)
        {
            var response = await _httpClient.GetAsync($"/api/Customer/{customerId}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<CustomerDetailResponse>();
        }
    }
}
