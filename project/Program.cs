using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project
{
    internal class Program
    {
        static void Main(string[] args)
        {

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("    EMPLOYEE / PROJECT MANAGEMENT SYSTEM");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Manage Departments");
                Console.WriteLine("2. Manage Employees");
                Console.WriteLine("3. Manage Projects");
                Console.WriteLine("4. Exit");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Enter your choice (1-4): ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ManageDepartments();
                        break;
                    case "2":
                        ManageEmployees();
                        break;
                    case "3":
                        ManageProjects();
                        break;
                    case "4":
                        exit = true;
                        Console.WriteLine("Thank you for using the system. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        #region Department Management

        static void ManageDepartments()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- DEPARTMENT MANAGEMENT ---");
                Console.WriteLine("1. Add Department");
                Console.WriteLine("2. Edit Department");
                Console.WriteLine("3. Delete Department");
                Console.WriteLine("4. Display Departments");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddDepartment();
                        break;
                    case "2":
                        EditDepartment();
                        break;
                    case "3":
                        DeleteDepartment();
                        break;
                    case "4":
                        DisplayDepartments();
                        Pause();
                        break;
                    case "5":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddDepartment()
        {
            Console.Clear();
            Console.WriteLine("--- ADD DEPARTMENT ---");
            Console.Write("Enter Department Name: ");
            string? name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Department name cannot be empty.");
                Pause();
                return;
            }

            using (var db = new AppDbContext())
            {
                var dept = new Department { Name = name.Trim() };
                db.Departments.Add(dept);
                db.SaveChanges();
                Console.WriteLine($"Department '{dept.Name}' added successfully!");
            }
            Pause();
        }

        static void EditDepartment()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT DEPARTMENT ---");
            using (var db = new AppDbContext())
            {
                var dept = SelectDepartment(db, "Select Department to Edit");
                if (dept == null) return;

                Console.WriteLine($"\nEditing Department: {dept.Name}");
                Console.Write($"Enter New Department Name [{dept.Name}]: ");
                string? newName = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(newName))
                {
                    dept.Name = newName.Trim();
                }

                // Sub-option: Assign Employee to Department
                Console.Write("Do you want to assign an Employee to this Department? (y/n): ");
                string? assignChoice = Console.ReadLine();
                if (assignChoice?.ToLower() == "y")
                {
                    var emp = SelectEmployee(db, "Select Employee to Assign to " + dept.Name);
                    if (emp != null)
                    {
                        emp.DepartmentId = dept.Id;
                        Console.WriteLine($"Assigned {emp.Name} to {dept.Name}.");
                    }
                }

                db.SaveChanges();
                Console.WriteLine("Department updated successfully!");
            }
            Pause();
        }

        static void DeleteDepartment()
        {
            Console.Clear();
            Console.WriteLine("--- DELETE DEPARTMENT ---");
            using (var db = new AppDbContext())
            {
                var dept = SelectDepartment(db, "Select Department to Delete");
                if (dept == null) return;

                db.Departments.Remove(dept);
                db.SaveChanges();
                Console.WriteLine($"Department '{dept.Name}' deleted successfully!");
            }
            Pause();
        }

        static void DisplayDepartments()
        {
            Console.Clear();
            Console.WriteLine("--- DEPARTMENTS LIST ---");
            using (var db = new AppDbContext())
            {
                var departments = db.Departments.Include(d => d.Employees).ToList();
                if (!departments.Any())
                {
                    Console.WriteLine("No departments found.");
                    return;
                }

                int serial = 1;
                foreach (var d in departments)
                {
                    Console.WriteLine($"\n[{serial}] Department: {d.Name}");
                    if (d.Employees.Any())
                    {
                        Console.WriteLine("    Employees:");
                        foreach (var emp in d.Employees)
                        {
                            Console.WriteLine($"      - {emp.Name} ({emp.JobTitle})");
                        }
                    }
                    else
                    {
                        Console.WriteLine("    Employees: None");
                    }
                    serial++;
                }
            }
        }

        #endregion

        #region Employee Management

        static void ManageEmployees()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- EMPLOYEE MANAGEMENT ---");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Edit Employee");
                Console.WriteLine("3. Delete Employee");
                Console.WriteLine("4. Display Employees");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        EditEmployee();
                        break;
                    case "3":
                        DeleteEmployee();
                        break;
                    case "4":
                        DisplayEmployees();
                        Pause();
                        break;
                    case "5":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("--- ADD EMPLOYEE ---");
            Console.Write("Enter Employee Name: ");
            string? name = Console.ReadLine();

            Console.Write("Enter Job Title: ");
            string? jobTitle = Console.ReadLine();

            Console.Write("Enter Salary: ");
            decimal.TryParse(Console.ReadLine(), out decimal salary);

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Employee name cannot be empty.");
                Pause();
                return;
            }

            using (var db = new AppDbContext())
            {
                var emp = new Employee
                {
                    Name = name.Trim(),
                    JobTitle = jobTitle?.Trim() ?? "Staff",
                    Salary = salary
                };

                Console.Write("Assign to a Department now? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    var dept = SelectDepartment(db, "Select Department");
                    if (dept != null)
                    {
                        emp.DepartmentId = dept.Id;
                    }
                }

                db.Employees.Add(emp);
                db.SaveChanges();
                Console.WriteLine($"Employee '{emp.Name}' added successfully!");
            }
            Pause();
        }

        static void EditEmployee()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT EMPLOYEE ---");
            using (var db = new AppDbContext())
            {
                var emp = SelectEmployee(db, "Select Employee to Edit");
                if (emp == null) return;

                // Reload employee with details
                emp = db.Employees
                    .Include(e => e.Department)
                    .Include(e => e.EmployeeProjects)
                    .ThenInclude(ep => ep.Project)
                    .FirstOrDefault(e => e.Id == emp.Id);

                if (emp == null) return;

                Console.WriteLine($"\n--- Editing Employee: {emp.Name} ---");

                // Edit Data (Display old data before edit so user can keep it by pressing Enter)
                Console.Write($"Enter Name [{emp.Name}]: ");
                string? newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName)) emp.Name = newName.Trim();

                Console.Write($"Enter Job Title [{emp.JobTitle}]: ");
                string? newJob = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newJob)) emp.JobTitle = newJob.Trim();

                Console.Write($"Enter Salary [{emp.Salary}]: ");
                string? newSalaryStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newSalaryStr) && decimal.TryParse(newSalaryStr, out decimal newSalary))
                {
                    emp.Salary = newSalary;
                }

                // Edit Department Assignment
                string currentDeptName = emp.Department != null ? emp.Department.Name : "None";
                Console.WriteLine($"Current Department: {currentDeptName}");
                Console.Write("Change Department? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    var dept = SelectDepartment(db, "Select New Department");
                    emp.DepartmentId = dept?.Id;
                }

                // Assign or Remove from Projects
                Console.WriteLine("\nProject Options:");
                Console.WriteLine("1. Assign to a new Project");
                Console.WriteLine("2. Remove from an assigned Project");
                Console.WriteLine("3. Keep project assignments unchanged");
                Console.Write("Choice: ");
                string? projChoice = Console.ReadLine();

                if (projChoice == "1")
                {
                    var proj = SelectProject(db, "Select Project to Assign");
                    if (proj != null)
                    {
                        bool exists = emp.EmployeeProjects.Any(ep => ep.ProjectId == proj.Id);
                        if (!exists)
                        {
                            emp.EmployeeProjects.Add(new EmployeeProject { EmployeeId = emp.Id, ProjectId = proj.Id });
                            Console.WriteLine($"Assigned to project '{proj.Name}'.");
                        }
                        else
                        {
                            Console.WriteLine("Employee is already assigned to this project.");
                        }
                    }
                }
                else if (projChoice == "2")
                {
                    if (emp.EmployeeProjects.Any())
                    {
                        Console.WriteLine("Assigned Projects:");
                        var map = new Dictionary<int, EmployeeProject>();
                        int s = 1;
                        foreach (var ep in emp.EmployeeProjects)
                        {
                            map[s] = ep;
                            Console.WriteLine($"{s}. {ep.Project.Name}");
                            s++;
                        }
                        Console.Write("Enter Serial Number of project to remove: ");
                        if (int.TryParse(Console.ReadLine(), out int sel) && map.ContainsKey(sel))
                        {
                            emp.EmployeeProjects.Remove(map[sel]);
                            Console.WriteLine("Project removed from employee.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Employee has no assigned projects.");
                    }
                }

                db.SaveChanges();
                Console.WriteLine("\nEmployee updated successfully!");
            }
            Pause();
        }

        static void DeleteEmployee()
        {
            Console.Clear();
            Console.WriteLine("--- DELETE EMPLOYEE ---");
            using (var db = new AppDbContext())
            {
                var emp = SelectEmployee(db, "Select Employee to Delete");
                if (emp == null) return;

                db.Employees.Remove(emp);
                db.SaveChanges();
                Console.WriteLine($"Employee '{emp.Name}' deleted successfully!");
            }
            Pause();
        }

        static void DisplayEmployees()
        {
            Console.Clear();
            Console.WriteLine("--- EMPLOYEES LIST ---");
            using (var db = new AppDbContext())
            {
                var employees = db.Employees
                    .Include(e => e.Department)
                    .Include(e => e.EmployeeProjects)
                    .ThenInclude(ep => ep.Project)
                    .ToList();

                if (!employees.Any())
                {
                    Console.WriteLine("No employees found.");
                    return;
                }

                int serial = 1;
                foreach (var emp in employees)
                {
                    string deptName = emp.Department != null ? emp.Department.Name : "Unassigned";
                    Console.WriteLine($"\n[{serial}] Employee Name: {emp.Name}");
                    Console.WriteLine($"    Job Title:  {emp.JobTitle}");
                    Console.WriteLine($"    Salary:     {emp.Salary:C}");
                    Console.WriteLine($"    Department: {deptName}");

                    if (emp.EmployeeProjects.Any())
                    {
                        Console.WriteLine("    Projects:");
                        foreach (var ep in emp.EmployeeProjects)
                        {
                            Console.WriteLine($"      - {ep.Project.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("    Projects:   None");
                    }
                    serial++;
                }
            }
        }

        #endregion

        #region Project Management

        static void ManageProjects()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("--- PROJECT MANAGEMENT ---");
                Console.WriteLine("1. Add Project");
                Console.WriteLine("2. Edit Project");
                Console.WriteLine("3. Delete Project");
                Console.WriteLine("4. Display Projects");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddProject();
                        break;
                    case "2":
                        EditProject();
                        break;
                    case "3":
                        DeleteProject();
                        break;
                    case "4":
                        DisplayProjects();
                        Pause();
                        break;
                    case "5":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddProject()
        {
            Console.Clear();
            Console.WriteLine("--- ADD PROJECT ---");
            Console.Write("Enter Project Name: ");
            string? name = Console.ReadLine();

            Console.Write("Enter Description: ");
            string? desc = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Project name cannot be empty.");
                Pause();
                return;
            }

            using (var db = new AppDbContext())
            {
                var proj = new Project
                {
                    Name = name.Trim(),
                    Description = desc?.Trim() ?? string.Empty
                };

                db.Projects.Add(proj);
                db.SaveChanges();
                Console.WriteLine($"Project '{proj.Name}' added successfully!");
            }
            Pause();
        }

        static void EditProject()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT PROJECT ---");
            using (var db = new AppDbContext())
            {
                var proj = SelectProject(db, "Select Project to Edit");
                if (proj == null) return;

                proj = db.Projects
                    .Include(p => p.EmployeeProjects)
                    .FirstOrDefault(p => p.Id == proj.Id);

                if (proj == null) return;

                Console.WriteLine($"\n--- Editing Project: {proj.Name} ---");
                Console.Write($"Enter Project Name [{proj.Name}]: ");
                string? newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName)) proj.Name = newName.Trim();

                Console.Write($"Enter Description [{proj.Description}]: ");
                string? newDesc = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newDesc)) proj.Description = newDesc.Trim();

                // Option: Assign Employee to Project
                Console.Write("Do you want to assign an Employee to this project? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    var emp = SelectEmployee(db, "Select Employee to Assign");
                    if (emp != null)
                    {
                        bool exists = proj.EmployeeProjects.Any(ep => ep.EmployeeId == emp.Id);
                        if (!exists)
                        {
                            proj.EmployeeProjects.Add(new EmployeeProject { EmployeeId = emp.Id, ProjectId = proj.Id });
                            Console.WriteLine($"Assigned employee '{emp.Name}' to project.");
                        }
                        else
                        {
                            Console.WriteLine("Employee is already assigned to this project.");
                        }
                    }
                }

                db.SaveChanges();
                Console.WriteLine("Project updated successfully!");
            }
            Pause();
        }

        static void DeleteProject()
        {
            Console.Clear();
            Console.WriteLine("--- DELETE PROJECT ---");
            using (var db = new AppDbContext())
            {
                var proj = SelectProject(db, "Select Project to Delete");
                if (proj == null) return;

                db.Projects.Remove(proj);
                db.SaveChanges();
                Console.WriteLine($"Project '{proj.Name}' deleted successfully!");
            }
            Pause();
        }

        static void DisplayProjects()
        {
            Console.Clear();
            Console.WriteLine("--- PROJECTS LIST ---");
            using (var db = new AppDbContext())
            {
                var projects = db.Projects
                    .Include(p => p.EmployeeProjects)
                    .ThenInclude(ep => ep.Employee)
                    .ToList();

                if (!projects.Any())
                {
                    Console.WriteLine("No projects found.");
                    return;
                }

                int serial = 1;
                foreach (var p in projects)
                {
                    Console.WriteLine($"\n[{serial}] Project Name: {p.Name}");
                    Console.WriteLine($"    Description:  {p.Description}");
                    if (p.EmployeeProjects.Any())
                    {
                        Console.WriteLine("    Assigned Employees:");
                        foreach (var ep in p.EmployeeProjects)
                        {
                            Console.WriteLine($"      - {ep.Employee.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("    Assigned Employees: None");
                    }
                    serial++;
                }
            }
        }

        #endregion

        #region Helper Methods (Serial Number Mapping & Input Utilities)

        // Helper to select a Department using Serial Number Mapping (Hides Database ID)
        static Department? SelectDepartment(AppDbContext db, string title)
        {
            var list = db.Departments.ToList();
            if (!list.Any())
            {
                Console.WriteLine("No departments available.");
                return null;
            }

            Console.WriteLine($"\n--- {title} ---");
            var map = new Dictionary<int, Department>();
            int serial = 1;
            foreach (var item in list)
            {
                map[serial] = item;
                Console.WriteLine($"{serial}. {item.Name}");
                serial++;
            }

            Console.Write("Select Serial Number (0 to cancel): ");
            if (int.TryParse(Console.ReadLine(), out int sel) && map.ContainsKey(sel))
            {
                return map[sel];
            }
            return null;
        }

        // Helper to select an Employee using Serial Number Mapping (Hides Database ID)
        static Employee? SelectEmployee(AppDbContext db, string title)
        {
            var list = db.Employees.ToList();
            if (!list.Any())
            {
                Console.WriteLine("No employees available.");
                return null;
            }

            Console.WriteLine($"\n--- {title} ---");
            var map = new Dictionary<int, Employee>();
            int serial = 1;
            foreach (var item in list)
            {
                map[serial] = item;
                Console.WriteLine($"{serial}. {item.Name}");
                serial++;
            }

            Console.Write("Select Serial Number (0 to cancel): ");
            if (int.TryParse(Console.ReadLine(), out int sel) && map.ContainsKey(sel))
            {
                return map[sel];
            }
            return null;
        }

        // Helper to select a Project using Serial Number Mapping (Hides Database ID)
        static Project? SelectProject(AppDbContext db, string title)
        {
            var list = db.Projects.ToList();
            if (!list.Any())
            {
                Console.WriteLine("No projects available.");
                return null;
            }

            Console.WriteLine($"\n--- {title} ---");
            var map = new Dictionary<int, Project>();
            int serial = 1;
            foreach (var item in list)
            {
                map[serial] = item;
                Console.WriteLine($"{serial}. {item.Name}");
                serial++;
            }

            Console.Write("Select Serial Number (0 to cancel): ");
            if (int.TryParse(Console.ReadLine(), out int sel) && map.ContainsKey(sel))
            {
                return map[sel];
            }
            return null;
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        #endregion
    }
}
