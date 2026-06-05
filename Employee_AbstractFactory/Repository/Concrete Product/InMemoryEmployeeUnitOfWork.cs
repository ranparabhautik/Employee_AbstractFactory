namespace Employee_AbstractFactory.Repository.Concrete_Product
{
    public class InMemoryEmployeeUnitOfWork : IUnitOfWork
    {
        public Task SaveChangesAsync()
        {
            return Task.CompletedTask;
        }
    }
}
