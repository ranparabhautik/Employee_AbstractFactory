using Employee_AbstractFactory.Repository.Abstract_Product_Factory;
using Employee_AbstractFactory.Repository.Concrete_Product;

namespace Employee_AbstractFactory.Repository.Concrete_Product_Factory
{
    public class InMemoryDataAccessFactory : DataAccessFactory
    {
        private readonly InMemoryEmployeeRepository _repo = new();
        public override IEmployeeRepository CreateEmployeeRepo()
        {
            return _repo;
        }

        public override IUnitOfWork CreateUnitOfWork()
        {
            return new InMemoryEmployeeUnitOfWork();
        }
    }
}
