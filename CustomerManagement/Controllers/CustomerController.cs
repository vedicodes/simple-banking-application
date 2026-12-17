using CustomerManagement.DTOs;
using CustomerManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService) 
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetAll()
        {
            return Ok(await _customerService.GetAllCustomersAsync());
        }

        [HttpGet("{id:guid}", Name = nameof(GetById))]
        public async Task<ActionResult<CustomerResponse>> GetById(Guid id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            return customer is null ? NotFound() : Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Create(CreateCustomerRequest request)
        {
            var created = await _customerService.CreateCustomerAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, UpdateCustomerRequest request)
        {
            var updated = await _customerService.UpdateCustomerAsync(id, request);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var deleted = await _customerService.DeleteCustomerAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
