namespace Employee_AbstractFactory.Repository.Abstract_Product_Factory
{
    public abstract class DataAccessFactory
    {
        public abstract IEmployeeRepository CreateEmployeeRepo();
        public abstract IUnitOfWork CreateUnitOfWork();
    }
}
