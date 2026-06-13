using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities.Enums;
using LMS_Proj.Repositories.Interfaces;

namespace LMS_Proj.Services.Validation.LoanVal
{
    public class NoOverdueLoansRule : ILoanValidationRule
    {
        private readonly ILoanRepository _loanRepository;
        public NoOverdueLoansRule(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task ValidateAsync(LoanRequest request)
        {
            var customerLoans = await _loanRepository.GetLoansByCustomerIdAsync(request.CustomerId);

            bool hasOverdue = customerLoans.Any(l => l.Status == LoanStatus.Overdue);
            if (hasOverdue)
            {
                throw new InvalidOperationException("ახალი სესხის აღება დაბლოკილია: მომხმარებელს უფიქსირდება ვადაგადაცილებული სესხი");
            }
        }
    }
}
