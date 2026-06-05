using Employee_AbstractFactory.Models;
using Employee_AbstractFactory.Repository;
using Employee_AbstractFactory.Repository.Abstract_Product_Factory;

namespace Employee_AbstractFactory.Services
{
    public class EmployeeServices
    {
        private readonly IEmployeeRepository _repo;
        private readonly IUnitOfWork _unitOfWork;
        public EmployeeServices(DataAccessFactory factory)
        {
            _repo = factory.CreateEmployeeRepo();
            _unitOfWork = factory.CreateUnitOfWork();
        }
        public async Task CreateEmployee(string name,decimal salary)
        {
            var employee = new Employees
            {
                Name = name,
                Salary = salary
            };
            await _repo.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<Employees>> GetAllEmployee()
        {
            return await _repo.GetAllAsync();
        }



    }
}
