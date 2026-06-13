using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities;

namespace LMS_Proj.Services.Validation.LoanVal
{
    public class LoanTermRangeRule : ILoanValidationRule
    {
        public Task ValidateAsync(LoanRequest request)
        {
            if (request.TermMonths < 6 || request.TermMonths > 60)
            {
                throw new ArgumentException("სესხის ვადა უნდა იყოს 6-დან 60 თვემდე.");
            }
            return Task.CompletedTask;
        }
    }
}
