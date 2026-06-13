using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities;

namespace LMS_Proj.Services.Validation.LoanVal
{
    public class LoanAmountRangeRule : ILoanValidationRule
    {
        public Task ValidateAsync(LoanRequest request)
        {
            if (request.Amount < 500 || request.Amount > 50000)
            {
                throw new ArgumentException("სესხის თანხა უნდა იყოს 500₾-დან 50,000₾-მდე");
            }
            return Task.CompletedTask;
        }
    }
}
