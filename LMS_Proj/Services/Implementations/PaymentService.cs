using LMS_Proj.DTOs.Requests;
using LMS_Proj.DTOs.Responses;
using LMS_Proj.Entities;
using LMS_Proj.Entities.Enums;
using LMS_Proj.Repositories.Interfaces;
using LMS_Proj.Services.Interfaces;
using LMS_Proj.Services.Validation.Payment;

namespace LMS_Proj.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly ILoanRepository _loanRepo;
        private readonly IPaymentRepository _paymentRepo;
        private readonly PaymentValidationEngine _validationEngine;

        public PaymentService(ILoanRepository loanRepo, IPaymentRepository paymentRepo, PaymentValidationEngine validationEngine)
        {
            _loanRepo = loanRepo;
            _paymentRepo = paymentRepo;
            _validationEngine = validationEngine;
        }

        public async Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest request)
        {
            var loan = await _loanRepo.GetByIdWithDetailsAsync(request.LoanId);
            if (loan == null)
            {
                throw new KeyNotFoundException("სესხი არ არსებობს");
            }

            if (loan.Status == LoanStatus.Closed)
            {
                throw new InvalidOperationException("სესხი დახურულია, გადახდა ვერ განხორციელდება");
            }

            if (loan.Status == LoanStatus.Rejected)
            {
                throw new InvalidOperationException("უარყოფილ სესხზე გადახდა ვერ განხორციელდება");
            }

            await _validationEngine.ExecuteAllRulesAsync(request, loan);

            decimal remainingMoney = request.Amount;
            decimal refundAmount = 0;

            var unpaidSchedules = loan.LoanSchedules.Where(s => !s.IsPaid).OrderBy(s => s.DueDate).ToList();

            foreach (var schedule in unpaidSchedules)
            {
                if (remainingMoney <= 0) break;

                decimal totalRequiredForThisMonth = schedule.TotalInstallment + schedule.PenaltyAmount;
                decimal amountNeededForThisMonth = totalRequiredForThisMonth - schedule.PaidAmount;

                if (remainingMoney >= amountNeededForThisMonth)
                {
                    remainingMoney -= amountNeededForThisMonth;
                    schedule.PaidAmount = totalRequiredForThisMonth;
                    schedule.IsPaid = true;
                }
                else
                {
                    schedule.PaidAmount += remainingMoney;
                    remainingMoney = 0;
                }
            }

            if (remainingMoney > 0)
            {
                refundAmount = remainingMoney;
            }

            decimal actualPaymentUsed = request.Amount - refundAmount;

            if (actualPaymentUsed > 0)
            {
                await _paymentRepo.AddAsync(new Payment 
                {
                    LoanId = request.LoanId,
                    Amount = actualPaymentUsed,
                    PaymentDate = DateTime.UtcNow                    
                });
            }

            if (loan.LoanSchedules.All(s => s.IsPaid))
            {
                if (loan.Status != LoanStatus.Closed)
                {
                    loan.Status = LoanStatus.Closed;
                    if (loan.Customer != null)
                    {
                        loan.Customer.CreditScore = Math.Min(1000, loan.Customer.CreditScore + 100);
                    }
                }
            }
            else if (loan.LoanSchedules.Any(s => !s.IsPaid && s.DueDate < DateTime.UtcNow))
            {
                loan.Status = LoanStatus.Overdue;
            }
            else
            {
                loan.Status = LoanStatus.Approved;
            }

            await _loanRepo.SaveChangesAsync();

            return new PaymentResponse
            {
                IsSuccess = true,
                RefundAmount = refundAmount,
                Message = refundAmount > 0 ? $"სესხი დაიხურა, ზედმეტი თანხა {refundAmount} ₾ დაგიბრუნდათ" : "გადახდა წარმატებით აისახა"
            };
            
        }
       
    }
}
