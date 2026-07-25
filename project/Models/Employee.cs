namespace project.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public decimal Salary { get; set; }

        // Foreign Key & Navigation property for Department (1 - Many)
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

        // Navigation property for Projects (Many - Many)
        public virtual ICollection<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();
    }
}
