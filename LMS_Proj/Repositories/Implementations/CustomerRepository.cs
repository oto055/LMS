using LMS_Proj.Data.Context;
using LMS_Proj.Entities;
using LMS_Proj.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LMS_Proj.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer); 
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsPersonalNumUniqueAsync(string personalNumber)
        {
            return !await _context.Customers.AnyAsync(c => c.PersonalNumber == personalNumber);
        }

    }
}
