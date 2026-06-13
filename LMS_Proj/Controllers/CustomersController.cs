using FluentValidation;
using LMS_Proj.DTOs.Requests;
using LMS_Proj.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LMS_Proj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ILoanService _loanService;
        private readonly IValidator<CustomerRequest> _validator;

        public CustomersController(ICustomerService customerService, ILoanService loanService, IValidator<CustomerRequest> validator)
        {
            _customerService = customerService;
            _loanService = loanService;
            _validator = validator;
        }

        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> Create([FromBody] CustomerRequest request)
        { 
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new { Error = e.ErrorMessage }));
            }

            var result = await _customerService.CreateCustomerAsync(request);
            return Ok(result);
        }

        [HttpGet("Loans")]
        public async Task<IActionResult> GetCustomerLoans([FromQuery] int customerId)
        {
            var result = await _loanService.GetCustomerLoansAsync(customerId);
            return Ok(result);
        }
    }
}
