using Employee_AbstractFactory.Models;

namespace Employee_AbstractFactory.Repository
{
    public interface IEmployeeRepository // abstract product
    {
        Task AddAsync(Employees emp);
        Task<Employees?> GetByIdAsync(Guid id);
        Task<List<Employees>> GetAllAsync();
    }
}
