using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities;
using LMS_Proj.Services.Validation.PaymentVal;

namespace LMS_Proj.Services.Validation.Payment
{
    public class PaymentValidationEngine
    {
        private readonly IEnumerable<IPaymentValidationRule> _rules;
        public PaymentValidationEngine(IEnumerable<IPaymentValidationRule> rules)
        {
            _rules = rules;
        }

        public async Task ExecuteAllRulesAsync(PaymentRequest request, Loan loan)
        {
            foreach (var rule in _rules)
            {
                await rule.ValidateAsync(request, loan);
            }
        }
    }
}
