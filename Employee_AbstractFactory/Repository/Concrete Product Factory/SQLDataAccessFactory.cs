using Employee_AbstractFactory.Data;
using Employee_AbstractFactory.Repository.Abstract_Product_Factory;
using Employee_AbstractFactory.Repository.Concrete_Product;

namespace Employee_AbstractFactory.Repository.Concrete_Product_Factory
{
    public class SQLDataAccessFactory(AppDbContext context) : DataAccessFactory
    {
        private readonly AppDbContext _context  =context;
        public override IEmployeeRepository CreateEmployeeRepo()
        {
            return new SQLEmployeeRepository(_context);
        }

        public override IUnitOfWork CreateUnitOfWork()
        {
            return new SQLEmployeeUnitOfWork(_context);
        }
    }
}
