using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities;

namespace LMS_Proj.Services.Validation.PaymentVal
{
    public interface IPaymentValidationRule
    {
        Task ValidateAsync(PaymentRequest request, Loan loan);
    }
}
