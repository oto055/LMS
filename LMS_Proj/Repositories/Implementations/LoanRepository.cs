using LMS_Proj.Data.Context;
using LMS_Proj.Entities;
using LMS_Proj.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LMS_Proj.Repositories.Implementations
{
    public class LoanRepository : ILoanRepository
    {
        private readonly AppDbContext _context;

        public LoanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Loan loan)
        {
            await _context.AddAsync(loan);
        }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            return await _context.Loans.FindAsync(id);
        }

        public async Task<Loan?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.LoanSchedules)
                .Include(l => l.Payments)
                .Include (l => l.Customer)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Loan>> GetLoansByCustomerIdAsync(int customerId)
        {
            return await _context.Loans
                .Where(l => l.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
