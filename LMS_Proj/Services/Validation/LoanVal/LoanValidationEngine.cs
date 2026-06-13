using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.Services.Validation.LoanVal
{
    public class LoanValidationEngine
    {
        private readonly IEnumerable<ILoanValidationRule> _rules;
        public LoanValidationEngine(IEnumerable<ILoanValidationRule> rules)
        { 
            _rules = rules;
        }

        public async Task ExecuteAllRulesAsync(LoanRequest request)
        {
            foreach (var rule in _rules)
            {
                await rule.ValidateAsync(request);
            }
        }
    }
}
