using FluentValidation;
using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.DTOs.Validators
{
    public class CustomerRequestValidator : AbstractValidator<CustomerRequest>
    {
        public CustomerRequestValidator()
        {
            RuleFor(x => x.Firstname).NotEmpty().WithMessage("FirstName სავალდებულოა");
            RuleFor(x => x.Lastname).NotEmpty().WithMessage("LastName სავალდებულოა");
            RuleFor(x => x.PersonalNumber).NotEmpty().Length(11).WithMessage("11 ნიშნა PersonalNumber აუცილებელია");
            RuleFor(x => x.CreditScore).GreaterThanOrEqualTo(300).WithMessage("საკრედიტო რეიტინგი უნდა იყოს მინიმუმ 300"); //Is not Needed
        }
    }
}
