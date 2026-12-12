# ITELEC2 Week 1 Activity

Name: Mia Abainza  
Section: BSIT 3.5

## Programs

- Program1_Hello: prints a greeting and my details.
- Program2_Profile: stores a student profile in variables and prints it.
- Program3_BillSplitter: shows integer division, remainder, and exact division.

## What I learned
- Compile errors I triggered: CS1002 (missing semicolon) and CS0103 (name does not exist in the current context).
- My prediction for 250 / 4 with int values was 62 and the result was 62 because integer division removes the decimal part.

Updated directly on GitHub for Step 10 practice pull.


## Week 5 - Integrated Student Records Management System

### Project Description

A Windows Forms application developed using C# that allows users to add, view, update, and delete student records. The application uses SQL Server LocalDB for data storage.

### Technologies Used

- C#
- .NET 10 Windows Forms
- Microsoft.Data.SqlClient 8.0.0
- SQL Server LocalDB
- Visual Studio

### Prerequisites

Before running the application, make sure the following are installed:

- Visual Studio with .NET desktop development workload
- .NET 10 SDK
- SQL Server Express LocalDB
- SQL Server Management Studio or another compatible SQL tool

### Database Setup

1. Open the SQL setup script located at `Week4_Prototype/Abainza_Mia_Week4_Setup.sql`.
2. Connect to `(localdb)\MSSQLLocalDB`.
3. Execute the setup script to create the `Week4DB` database and Students table.
4. Verify that the database and table were created successfully.

### How to Run the Application

1. Open the solution file `Week3_Prototype.slnx`.
2. Set `Week3_Prototype` as the startup project.
3. Build the project.
4. Run the application using Visual Studio.
5. Use the form to add, view, update, and delete student records.

### Main Classes

- `Program`: Starts the application.
- `Form1`: Handles the graphical user interface, user input, and validation.
- `StudentRepository`: Handles database connections and CRUD operations.

### Database Connection

The application uses SQL Server LocalDB with the following configuration:

- Server: `(localdb)\MSSQLLocalDB`
- Database: `Week4DB`
- Authentication: Windows Integrated Authentication

No database passwords or personal credentials are included in this repository.

## Week 7–8 - Finalization, Testing and Documentation

### Additional System Features

- User registration and login.
- Student record management (Add, View, Update, Delete).
- Input validation and CSV export.
- PBKDF2 password hashing.
- Application logging and saved course preference.

### User Guide

1. Register an account and log in.
2. Add, view, update, or delete student records.
3. Export student records using the CSV export function.
4. Log out after using the application.

### System Architecture

The system uses Windows Forms for the user interface, C# for application logic, and SQL Server LocalDB for database storage. Application logs and saved preferences are stored in the user's AppData folder.

### Security Features

- Passwords are protected using PBKDF2 hashing.
- Parameterized queries are used for database operations.
- Passwords are not included in application logs.

### Known Limitations

- Designed for Windows desktop environments.
- Uses a local SQL Server database.
- No cloud synchronization is available.
- Database setup is required before running the application.

### Maintenance

- Back up the database regularly.
- Check application logs when troubleshooting.
- Test system functions after code changes.
- Keep documentation updated.

### Testing and UAT

The system underwent functional testing and regression checking. A representative volunteer user completed five UAT scenarios: login, add student, update student, CSV export, and logout. All five scenarios passed.

UAT results and screenshots are available in `Week7-8_UAT_Results.md` and `Week7-8_Evidence`.