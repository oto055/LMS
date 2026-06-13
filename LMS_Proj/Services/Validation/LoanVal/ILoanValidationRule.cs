using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.Services.Validation.LoanVal
{
    public interface ILoanValidationRule
    {
        Task ValidateAsync(LoanRequest request);

    }
}
