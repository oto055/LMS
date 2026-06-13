using LMS_Proj.Entities;

namespace LMS_Proj.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);
        Task SaveChangesAsync();

        Task<bool> IsPersonalNumUniqueAsync(string personalNumber);
    }
}
