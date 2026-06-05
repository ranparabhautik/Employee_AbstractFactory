namespace Employee_AbstractFactory.Models
{
    public class Employees
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public decimal Salary { get; set; }
    }
}
