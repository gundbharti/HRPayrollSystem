# HR Payroll Management System

A full-stack Payroll Management application built using **ASP.NET Core 8**, **MVC**, **Web API**, **Dapper**, **ADO.NET**, and **SQL Server**.

## Key Features

* Employee Payroll Processing
* Monthly Payroll Generation
* Employee Payslip Retrieval
* Attendance-Based Salary Calculation
* Duplicate Payroll Prevention
* Future Month Validation
* Global Exception Handling
* Responsive MVC Dashboard

## Technology Stack

### Backend

* ASP.NET Core 8 Web API
* Dapper
* ADO.NET
* SQL Server
* Stored Procedures

### Frontend

* ASP.NET Core MVC
* HTML5
* Bootstrap 5
* JavaScript (Fetch API)

## Architecture

Controller → Service → Repository → Dapper/ADO.NET → SQL Server

## API Endpoints

* GET `/api/employees`
* POST `/api/payroll/run`
* GET `/api/payroll/{month}/{year}`
* GET `/api/payroll/{runId}/slip/{employeeId}`

## Highlights

* Clean Layered Architecture
* Repository Pattern Implementation
* DTO-Based API Contracts
* Business Rule Validations
* User-Friendly Payroll Dashboard

  ## Database Setup

Execute the scripts from the `HRPayrollDB` folder in the following order:

1. 01_CreateTables.sql
2. 02_SeedData.sql
3. 03_StoredProcedures.sql

Update the connection string and run the application.

## Running the Application

Configure the following startup projects in Visual Studio:

* **HRPayroll.API** (Backend Web API)
* **HRPayroll.Web** (MVC Frontend)

### Steps

1. Right-click the Solution.
2. Select **Configure Startup Projects**.
3. Choose **Multiple Startup Projects**.
4. Set both projects to **Start**:

   * HRPayroll.API
   * HRPayroll.Web
5. Run the solution.

The MVC application consumes the APIs exposed by the HRPayroll.API project.


## Author

**Bharti Pawar**
ASP.NET Full Stack Developer
