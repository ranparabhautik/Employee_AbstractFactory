namespace Employee_AbstractFactory.Repository
{
    public interface IUnitOfWork // abstract product
    {
        Task SaveChangesAsync();
    }
}
