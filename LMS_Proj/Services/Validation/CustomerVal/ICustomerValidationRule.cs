using LMS_Proj.DTOs.Requests;

namespace LMS_Proj.Services.Validation.CustomerVal
{
    public interface ICustomerValidationRule
    {
        Task ValidateAsync(CustomerRequest request);
    }
}
