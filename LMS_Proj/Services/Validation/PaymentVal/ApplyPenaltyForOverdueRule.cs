using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities;
using LMS_Proj.Entities.Enums;

namespace LMS_Proj.Services.Validation.PaymentVal
{
    public class ApplyPenaltyForOverdueRule : IPaymentValidationRule
    {
        public Task ValidateAsync(PaymentRequest request, Loan loan)
        {
            var today = DateTime.UtcNow;
            bool isOverdue = false;

            foreach (var schedule in loan.LoanSchedules.Where(s => !s.IsPaid))
            {
                if (schedule.DueDate < today)
                {
                    isOverdue = true;
                    if (schedule.PenaltyAmount == 0)
                    {
                        schedule.PenaltyAmount = 20.00m; // ერთჯერადი ჯარიმა 20₾
                        if (loan.Customer != null)
                        {
                            loan.Customer.CreditScore = Math.Max(0, loan.Customer.CreditScore - 50);
                        }
                    }
                }

            }
            if (isOverdue)
            {
                loan.Status = LoanStatus.Overdue;
            }

            return Task.CompletedTask;
        }
    }
}
