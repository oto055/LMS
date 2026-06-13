using FluentValidation;
using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.DTOs.Validators
{
    public class LoanRequestValidator : AbstractValidator<LoanRequest>
    {
        public LoanRequestValidator() 
        {
            RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("მომხმარებლის ID არასწორია");
        }
    }
}
