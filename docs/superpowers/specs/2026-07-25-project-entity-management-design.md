# Design Specification: Employee / Project Management System

## 1. Overview
A beginner-friendly C# Console Application for managing Departments, Employees, and Projects using EF Core Code-First approach with a SQLite database. The code will be clean, simple, and structured like a beginner C# student project without complex architectural overengineering.

## 2. Models & Data Structure (EF Core Code-First)

### Domain Models
1. **Department**
   - `int Id` (Primary Key, hidden from user)
   - `string Name`
   - `List<Employee> Employees`

2. **Employee**
   - `int Id` (Primary Key, hidden from user)
   - `string Name`
   - `string JobTitle`
   - `decimal Salary`
   - `int? DepartmentId` (Foreign Key to Department)
   - `Department? Department` (Navigation property)
   - `List<EmployeeProject> EmployeeProjects` (Many-to-Many Join link)

3. **Project**
   - `int Id` (Primary Key, hidden from user)
   - `string Name`
   - `string Description`
   - `List<EmployeeProject> EmployeeProjects` (Many-to-Many Join link)

4. **EmployeeProject** (Explicit Join Entity)
   - `int EmployeeId`
   - `Employee Employee`
   - `int ProjectId`
   - `Project Project`

### Database Context (`AppDbContext`)
- Provider: `Microsoft.EntityFrameworkCore.Sqlite`
- Database File: `ProjectManagement.db`
- Primary Key configuration for `EmployeeProject` via `OnModelCreating` (`builder.Entity<EmployeeProject>().HasKey(ep => new { ep.EmployeeId, ep.ProjectId });`).
- Seed data initialized on startup if database is empty.

## 3. Key Design Requirements

### Hiding Database IDs (Serial Number Dictionary Mapping)
- The user will never see internal database `Id` values (e.g., 104, 502).
- Whenever selecting an item (Employee, Department, Project), the console prints a numbered list starting at 1:
  ```text
  1. IT Department
  2. HR Department
  ```
- A `Dictionary<int, int>` maps `[Serial Number 1..N]` -> `[Real Database Id]`.
- User inputs serial number (e.g., `1`), system retrieves entity using `map[1]`.

### Edit Flow with Old Data Display
- When editing any record, current value is displayed:
  ```text
  Enter Name [Current Name]: 
  ```
- If the user presses Enter (empty input), the existing value is kept.

### Seed Data
- On application launch, if the database is empty:
  - Add 2 Departments: "IT", "Human Resources".
  - Add 3 Employees: "Ahmed Ali", "Mona Hassan", "Omar Khaled".
  - Add 2 Projects: "E-Commerce Website", "Mobile Application".
  - Assign employees to departments and projects.

## 4. User Interface Structure (Console App)

Simple menu loop (`while` loop with `switch` statements):
1. **Manage Departments**
   - Add Department
   - Edit Department (Name, Assign Employees)
   - Delete Department
   - Display Departments (Lists all departments & their employees)
2. **Manage Employees**
   - Add Employee
   - Edit Employee (Data, Change Department, Add/Remove Project)
   - Delete Employee
   - Display Employees (Lists all employees & their department + projects)
3. **Manage Projects**
   - Add Project
   - Edit Project (Data, Assign Employee)
   - Delete Project
   - Display Projects (Lists all projects & their assigned employees)
4. **Exit**
