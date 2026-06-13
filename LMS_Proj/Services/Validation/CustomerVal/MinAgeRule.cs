using LMS_Proj.DTOs.Requests;
using LMS_Proj.Entities;

namespace LMS_Proj.Services.Validation.CustomerVal
{
    public class MinAgeRule : ICustomerValidationRule
    {
        public Task ValidateAsync(CustomerRequest request)
        {
            var age = DateTime.Today.Year - request.BirthDate.Year;
            if (request.BirthDate.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            if (age < 18)
            {
                throw new ArgumentException("მომხმარებელი უნდა იყო მინიმუმ 18 წლის.");
            }
            return Task.CompletedTask;
        }
    }
}
