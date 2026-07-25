

## Project Description

Design Employee / Project Management System

- Using SQLite Database
- Using Code First Approach
  
  ### Domain classes
- Department
- Employee
- Projects

### Domain Classes Relation

- Department (one)   ------  Employee  (Many)
- Project (many)  ------ Employee (many)

### Project Requirements

User should be able to :

- **Add**
  
  - Employee
  - Department
  - Project

- **Edit**
  
  - Employee
    - Employee Data
    - Assign Employee to Department
    - Assign/Remove   Employee To/From Project
  - Department
    - Department Data
    - Assign Employee to Department
  - Project
    - Project Data
    - Assign Employee to project

- **Delete**
  
  - Employee
  - Department
  - Project

- **Display**
  
  - Employee Data (include department, Projects )
  - Department Data (include Employees)
  - Project Data (include Employees)

[!WARNING] ⚠️
Important Note :

- do not show ID for the user for selecting ( department / project / employee) You may use Dictionary Pair (serial number(1,2,3,...) / actual ID) or any other mean 
- in **Edit** display old Data for the user  before edit so he can keep it

### Deliverables

Solution include Source Code and  XXX.db file (SQLite Database)
