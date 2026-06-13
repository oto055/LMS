using LMS_Proj.DTOs.Requests;
using LMS_Proj.DTOs.Responses;

namespace LMS_Proj.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest request);
    }
}
