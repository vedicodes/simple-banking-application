using CustomerManagement.Clients;
using CustomerManagement.DTOs;
using CustomerManagement.Entities;
using CustomerManagement.Repositories;

namespace CustomerManagement.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAccountServiceClient _accountServiceClient;

        public CustomerService(ICustomerRepository customerRepository, IAccountServiceClient accountServiceClient)
        {
            _customerRepository = customerRepository;
            _accountServiceClient = accountServiceClient;
        }

        public async Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest createCustomer)
        {
            Customer customer = new()
            {
                Email = createCustomer.Email,
                Firstname = createCustomer.Firstname,
                Lastname = createCustomer.Lastname,
                Id = Guid.CreateVersion7()
            };

            await _customerRepository.AddAsync(customer);

            return new CustomerResponse
            {
                Email = customer.Email,
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Id = customer.Id
            };
        }

        public async Task<IEnumerable<CustomerResponse>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            return customers.Select(customer => new CustomerResponse
            {
                Email = customer.Email,
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Id = customer.Id
            });
        }

        public async Task<CustomerResponse?> GetCustomerByIdAsync(Guid id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                return null;

            return new CustomerResponse
            {
                Email = customer.Email,
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Id = customer.Id
            };
        }

        public async Task<bool> UpdateCustomerAsync(Guid id, UpdateCustomerRequest updateCustomer)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                return false;

            customer.Firstname = updateCustomer.Firstname;
            customer.Lastname = updateCustomer.Lastname;
            customer.Email = updateCustomer.Email;

            return await _customerRepository.UpdateAsync(customer);
        }

        public async Task<bool> DeleteCustomerAsync(Guid id)
        {
            await _accountServiceClient.DeleteCustomerAccountByIdAsync(id);
            return await _customerRepository.DeleteAsync(id);
        }
    }
}