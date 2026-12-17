using AccountManagement.DTOs;
using AccountManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccountManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPatch("{customerId:guid}/Deposit")]
        public async Task<ActionResult<bool>> Deposit(Guid customerId, DepositAmountRequest request)
        {
            if (request is null || request.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");
            
            var updated = await _accountService.DepositMoneyAsync(customerId, request.Amount);
            return updated ? NoContent() : NotFound();
        }

        [HttpPatch("{customerId:guid}/Withdraw")]
        public async Task<ActionResult<bool>> Withdraw(Guid customerId, WithdrawAmountRequest request)
        {
            if (request is null || request.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");

            var updated = await _accountService.WithdrawMoneyAsync(customerId, request.Amount);
            return updated ? NoContent() : NotFound();
        }

        [HttpGet("{customerId:guid}", Name = nameof(GetById))]
        public async Task<ActionResult> GetById(Guid customerId)
        {
            if (customerId == Guid.Empty)
                return BadRequest("Invalid customer id provided.");

            var account = await _accountService.GetAccountByCustomerIdAsync(customerId);
            return account is null ? NotFound() : Ok(account);
        }

        [HttpDelete("{customerId:guid}")]
        public async Task<ActionResult> Delete(Guid customerId)
        {
            if (customerId == Guid.Empty)
                return BadRequest("Invalid customer id provided.");

            var deleted = await _accountService.DeleteAccountByCustomerIdAsync(customerId);
            return deleted ? NoContent() : NotFound();
        }
    }
}
