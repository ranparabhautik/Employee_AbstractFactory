using Employee_AbstractFactory.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_AbstractFactory.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        public DbSet<Employees> Employeess { get; set; }
    }
}
