using LMS_Proj.DTOs.Requests;
using LMS_Proj.Repositories.Interfaces;

namespace LMS_Proj.Services.Validation.CustomerVal
{
    public class PersonalNumUniqueRule : ICustomerValidationRule
    {
        private readonly ICustomerRepository _customerRepository;
        public PersonalNumUniqueRule(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task ValidateAsync(CustomerRequest request)
        { 
            var isUnique = await _customerRepository.IsPersonalNumUniqueAsync(request.PersonalNumber);
            if (!isUnique)
            {
                throw new InvalidOperationException("მომხმარებელი ამ პირადი ნომრით უკვე არსებობს.");
            }
        }
    }
}
