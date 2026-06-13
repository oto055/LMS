using LMS_Proj.DTOs.Requests;
using LMS_Proj.DTOs.Responses;
using LMS_Proj.Entities;
using LMS_Proj.Repositories.Interfaces;
using LMS_Proj.Services.Interfaces;
using LMS_Proj.Services.Validation.CustomerVal;

namespace LMS_Proj.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly CustomerValidationEngine _validationEngine;

        public CustomerService(ICustomerRepository customerRepo, CustomerValidationEngine validationEngine)
        { 
            _customerRepo = customerRepo;
            _validationEngine = validationEngine;
        }

        public async Task<CustomerResponse> CreateCustomerAsync(CustomerRequest request)
        {
            await _validationEngine.ExecuteAllRulesAsync(request);

            var customer = new Customer
            {
                FirstName = request.Firstname,
                LastName = request.Lastname,
                PersonalNumber = request.PersonalNumber,
                BirthDate = request.BirthDate,
                CreditScore = request.CreditScore
            };

            await _customerRepo.AddAsync(customer);
            await _customerRepo.SaveChangesAsync();

            return new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PersonalNumber = customer.PersonalNumber,
                CreditScore = customer.CreditScore
            };
        }
    }
}
