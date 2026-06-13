using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.Services.Validation.CustomerVal
{
    public class CustomerValidationEngine
    {
        private readonly IEnumerable<ICustomerValidationRule> _rules;
        public CustomerValidationEngine(IEnumerable<ICustomerValidationRule> rules)
        {
            _rules = rules;
        }

        public async Task ExecuteAllRulesAsync(CustomerRequest request)
        {
            foreach (var rule in _rules)
            {
                await rule.ValidateAsync(request);
            }
        }
    }
}
