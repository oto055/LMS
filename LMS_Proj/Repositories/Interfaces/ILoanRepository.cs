using LMS_Proj.Entities;

namespace LMS_Proj.Repositories.Interfaces
{
    public interface ILoanRepository
    {
        Task<Loan?> GetByIdAsync(int id);
        Task<Loan?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId);
        Task AddAsync(Loan loan);
        Task SaveChangesAsync();

    }
}
