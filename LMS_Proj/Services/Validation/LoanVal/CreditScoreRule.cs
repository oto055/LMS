using LMS_Proj.DTOs.Requests;
using LMS_Proj.Repositories.Interfaces;

namespace LMS_Proj.Services.Validation.LoanVal
{
    public class CreditScoreRule : ILoanValidationRule
    {
        private readonly ICustomerRepository _customerRepository;
        public CreditScoreRule(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task ValidateAsync(LoanRequest request)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                throw new KeyNotFoundException("მომხმარებელი ვერ მოიძებნა");
            }

            if (customer.CreditScore < 300)
            {
                throw new InvalidOperationException("სესხის გაცემა უარყოფილია: არასაკმარისი საკრედიტო რეიტინგი");
            }
        }
    }
}
