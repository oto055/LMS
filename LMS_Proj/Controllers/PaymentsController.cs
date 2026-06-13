using FluentValidation;
using LMS_Proj.DTOs.Requests;
using LMS_Proj.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LMS_Proj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IValidator<PaymentRequest> _validator;

        public PaymentsController(IPaymentService paymentService, IValidator<PaymentRequest> validator)
        {
            _paymentService = paymentService;
            _validator = validator;
        }

        [HttpPost]
        public async Task<IActionResult> MakePayment([FromBody] PaymentRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new { Error = e.ErrorMessage }));
            }

            var response = await _paymentService.ProcessPaymentAsync(request);
            return Ok(response);
        }


    }
}
