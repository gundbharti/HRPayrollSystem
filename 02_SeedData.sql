USE HRPayrollDB;
GO

INSERT INTO Departments (DepartmentName)
VALUES
('Human Resources'),
('Information Technology');
 

 INSERT INTO Employees
(
    EmployeeCode,
    EmployeeName,
    DepartmentId,
    BasicSalary
)
VALUES
('EMP001','Ankita Khade',1,30000),
('EMP002','Bharti Pawar',1,35000),
('EMP003','Pruthwi Garale',2,40000),
('EMP004','Pooja fund',2,45000),
('EMP005','Nihar Pawar',2,50000);

INSERT INTO Attendance
(
    EmployeeId,
    Month,
    Year,
    WorkingDays,
    DaysPresent
)
VALUES
(1,6,2026,26,24),
(2,6,2026,26,22),
(3,6,2026,26,26),
(4,6,2026,26,25),
(5,6,2026,26,20);

select * from Departments 

select * from Employees

select * from Attendance
