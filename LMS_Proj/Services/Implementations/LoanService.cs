using LMS_Proj.DTOs.Requests;
using LMS_Proj.DTOs.Responses;
using LMS_Proj.Entities;
using LMS_Proj.Entities.Enums;
using LMS_Proj.Repositories.Interfaces;
using LMS_Proj.Services.Interfaces;
using LMS_Proj.Services.Validation.LoanVal;

namespace LMS_Proj.Services.Implementations
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly LoanValidationEngine _loanValidationEngine;

        public LoanService(ILoanRepository loanRepo, ICustomerRepository customerRepo, LoanValidationEngine loanValidationEngine)
        {
            _loanRepo = loanRepo;
            _customerRepo = customerRepo;
            _loanValidationEngine = loanValidationEngine;
        }

        public async Task<LoanResponse> ApplyForLoanAsync(LoanRequest request)
        {
            await _loanValidationEngine.ExecuteAllRulesAsync(request);

            var customer = await _customerRepo.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                throw new KeyNotFoundException("მომხმარებელი უნდა არსებობდეს ბაზაში");
            }
            // PMT
            decimal monthlyRate = request.InterestRate / 12 / 100;
            double ratePower = Math.Pow((double)(1 + monthlyRate), request.TermMonths);
            decimal monthlyPayment = request.Amount * (monthlyRate * (decimal)ratePower) / ((decimal)ratePower - 1);

            var loan = new Loan
            {
                CustomerId = request.CustomerId,
                Amount = request.Amount,
                InterestRate = request.InterestRate,
                TermMonths = request.TermMonths,
                MonthlyPayment = monthlyPayment,
                Status = LoanStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            // Rejection Idea is no longer used, since we included CreditScoreRule
            // If that rule is not used Loan will be created with the Rejected Status
            // It will not be useable, or payable, but we will store the information about unsuccessful/Rejected Loans
            // For now this logic is no longer used, since we prefered ValidationEngine (Including CreditScoreRule)
            if (customer.CreditScore < 300)
            {
                loan.Status = LoanStatus.Rejected; 
                                                   
            }                                       
            else
            {
                loan.Status = LoanStatus.Approved;
            }

            if (loan.Status == LoanStatus.Approved)
            {

                decimal remainingBalance = request.Amount;
                for (int i = 1; i <= request.TermMonths; i++) 
                {
                    decimal interestAmount = remainingBalance * monthlyRate;
                    decimal principalAmount = monthlyPayment - interestAmount;
                    remainingBalance -= principalAmount;

                    loan.LoanSchedules.Add(new LoanSchedule
                    {
                        DueMonth = i,
                        DueDate = DateTime.UtcNow.AddMonths(i),
                        PrincipalAmount = principalAmount,
                        InterestAmount = interestAmount,
                        TotalInstallment = monthlyPayment, //PMT
                        RemainingBalance = remainingBalance < 0 ? 0 : remainingBalance
                    });
                }
            }

            await _loanRepo.AddAsync(loan);
            await _loanRepo.SaveChangesAsync();

            return new LoanResponse
            {
                Id = loan.Id,
                CustomerId = loan.CustomerId,
                Amount = loan.Amount,
                MonthlyPayment = loan.MonthlyPayment,
                Status = loan.Status.ToString(),
                CreatedAt = DateTime.UtcNow
            };
        }

        public async Task<IEnumerable<LoanResponse>> GetCustomerLoansAsync(int customerId)
        {
            var customer = await _customerRepo.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new KeyNotFoundException("ბაზაში მომხმარებელი ვერ მოიძებნა");
            }

            var loans = await _loanRepo.GetLoansByCustomerIdAsync(customerId);
            return loans.Select(loan => new LoanResponse 
            { 
                Id=loan.Id,
                CustomerId=loan.CustomerId,
                Amount = loan.Amount,
                MonthlyPayment=loan.MonthlyPayment,
                Status = loan.Status.ToString(),
                CreatedAt = loan.CreatedAt
            });
        }

        public async Task<LoanResponse> GetLoanByIdAsync(int id)
        {
            var loan = await _loanRepo.GetByIdAsync(id);
            if (loan == null)
            {
                throw new KeyNotFoundException("სესხი ვერ მოიძებნა");
            }

            return new LoanResponse
            {
                Id = loan.Id,
                CustomerId = loan.CustomerId,
                Amount = loan.Amount,
                MonthlyPayment = loan.MonthlyPayment,
                Status = loan.Status.ToString(),
                CreatedAt = loan.CreatedAt
            };
        }
    }
}
