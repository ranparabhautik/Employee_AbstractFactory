using Employee_AbstractFactory.Data;
using Employee_AbstractFactory.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_AbstractFactory.Repository.Concrete_Product
{
    public class SQLEmployeeRepository(AppDbContext context) : IEmployeeRepository
    {
        private readonly AppDbContext _context = context;
        public async Task AddAsync(Employees emp)
        {
            await _context.Employeess.AddAsync(emp);
        }

        public async Task<List<Employees>> GetAllAsync()
        {
            return await _context.Employeess.ToListAsync();
        }

        public async Task<Employees> GetByIdAsync(Guid id)
        {
            return await _context.Employeess.FindAsync(id);
        }
    }
}
