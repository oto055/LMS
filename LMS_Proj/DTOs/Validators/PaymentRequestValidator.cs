using FluentValidation;
using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.DTOs.Validators
{
    public class PaymentRequestValidator : AbstractValidator<PaymentRequest>
    {
        public PaymentRequestValidator() 
        {
            RuleFor(x => x.LoanId).GreaterThan(0).WithMessage("სესხის ID არასწორია");
            RuleFor(x => x.Amount).GreaterThan(0).WithMessage("გადახდის თანხა უნდა იყოს 0-ზე მეტი");
        }

    }
}
