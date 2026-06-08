CREATE DATABASE HRPayrollDB;
GO

USE HRPayrollDB;
GO
 
 --Department Table
CREATE TABLE Departments
(
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);


  --Employees Table
  CREATE TABLE Employees
(
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode NVARCHAR(20) NOT NULL UNIQUE,
    EmployeeName NVARCHAR(150) NOT NULL,
    DepartmentId INT NOT NULL,
    BasicSalary DECIMAL(18,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Employees_Departments
    FOREIGN KEY (DepartmentId)
    REFERENCES Departments(DepartmentId)
);


  -- Attendance Table
  CREATE TABLE Attendance
(
    AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    [Month] INT NOT NULL,
    [Year] INT NOT NULL,
    WorkingDays INT NOT NULL,
    DaysPresent INT NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Attendance_Employees
    FOREIGN KEY(EmployeeId)
    REFERENCES Employees(EmployeeId)
);

ALTER TABLE Attendance
ADD CONSTRAINT CK_Attendance_DaysPresent
CHECK (DaysPresent <= WorkingDays);

CREATE INDEX IX_Attendance_EmployeeId
ON Attendance(EmployeeId);

CREATE UNIQUE INDEX IX_Attendance_Employee_Month_Year
ON Attendance(EmployeeId, Month, Year);


--Payroll Header table.
CREATE TABLE PayrollRuns
(
    PayrollRunId INT IDENTITY(1,1) PRIMARY KEY,
    [Month] INT NOT NULL,
    [Year] INT NOT NULL,
    RunDate DATETIME NOT NULL DEFAULT GETDATE(),
    IsFinalized BIT NOT NULL DEFAULT 1
);

CREATE UNIQUE INDEX IX_PayrollRuns_MonthYear
ON PayrollRuns([Month],[Year]);


  --PayrollDetails Table
  CREATE TABLE PayrollDetails
(
    PayrollDetailId INT IDENTITY(1,1) PRIMARY KEY,

    PayrollRunId INT NOT NULL,
    EmployeeId INT NOT NULL,

    BasicSalary DECIMAL(18,2) NOT NULL,
    WorkingDays INT NOT NULL,
    DaysPresent INT NOT NULL,

    GrossPay DECIMAL(18,2) NOT NULL,
    PFDeduction DECIMAL(18,2) NOT NULL,
    ProfessionalTax DECIMAL(18,2) NOT NULL,
    NetPay DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_PayrollDetails_PayrollRuns
    FOREIGN KEY(PayrollRunId)
    REFERENCES PayrollRuns(PayrollRunId),

    CONSTRAINT FK_PayrollDetails_Employees
    FOREIGN KEY(EmployeeId)
    REFERENCES Employees(EmployeeId)
);

CREATE INDEX IX_PayrollDetails_PayrollRunId
ON PayrollDetails(PayrollRunId);

CREATE INDEX IX_PayrollDetails_EmployeeId
ON PayrollDetails(EmployeeId);