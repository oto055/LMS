using LMS_Proj.DTOs.Requests;
using LMS_Proj.DTOs.Responses;

namespace LMS_Proj.Services.Interfaces
{
    public interface ILoanService
    {
        Task<LoanResponse> ApplyForLoanAsync(LoanRequest request);
        Task<LoanResponse> GetLoanByIdAsync(int id);
        Task<IEnumerable<LoanResponse>> GetCustomerLoansAsync(int customerId);

    }
}
