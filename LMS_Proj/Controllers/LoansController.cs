using FluentValidation;
using LMS_Proj.DTOs.Requests;
using LMS_Proj.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LMS_Proj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;
        private readonly IValidator<LoanRequest> _validator;

        public LoansController(ILoanService loanService, IValidator<LoanRequest> validator)
        {
            _loanService = loanService;
            _validator = validator;
        }

        [HttpPost("CreateApplication")]
        public async Task<IActionResult> CreateApplication([FromBody] LoanRequest request)
        { 
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new { Error = e.ErrorMessage}));
            }
            
            var result = await _loanService.ApplyForLoanAsync(request);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLoanStatus(int id)
        { 
            var result = await _loanService.GetLoanByIdAsync(id);
            return Ok(result);
        }
    }
}
