namespace project.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property: One Department has Many Employees
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
