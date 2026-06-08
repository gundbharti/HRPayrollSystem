using Dapper;
using HRPayroll.API.Data;
using HRPayroll.Core.Entities;

using HRPayroll.Core.Interfaces.Repositories;

namespace HRPayroll.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DapperContext _context;

        public EmployeeRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            const string query = @"
            SELECT
                EmployeeId,
                EmployeeCode,
                EmployeeName,
                DepartmentId,
                BasicSalary,
                IsActive
            FROM Employees
            WHERE IsActive = 1";

            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<Employee>(query);
        }
    }
}

