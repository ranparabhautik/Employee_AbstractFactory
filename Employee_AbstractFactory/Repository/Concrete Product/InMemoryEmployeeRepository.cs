using Employee_AbstractFactory.Models;

namespace Employee_AbstractFactory.Repository.Concrete_Product
{
    public class InMemoryEmployeeRepository : IEmployeeRepository
    {
        private readonly List<Employees> _employeeList = new();
        public Task AddAsync(Employees emp)
        {
            _employeeList.Add(emp);
            return Task.CompletedTask;
        }

        public  Task<List<Employees>> GetAllAsync()
        {
            return  Task.FromResult(_employeeList.ToList());
            
        }

        public Task<Employees?> GetByIdAsync(Guid id)
        {
            var emp = _employeeList.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(emp);
        }
    }
}
