using Employee_AbstractFactory.Data;

namespace Employee_AbstractFactory.Repository.Concrete_Product
{
    public class SQLEmployeeUnitOfWork(AppDbContext context) : IUnitOfWork
    {
        private readonly AppDbContext _context = context;
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
