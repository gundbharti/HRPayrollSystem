using Dapper;
using HRPayroll.API.Data;
using HRPayroll.Core.DTOs;
using HRPayroll.Core.Interfaces.Repositories;
using System.Data;

namespace HRPayroll.API.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly DapperContext _context;

        public PayrollRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task RunPayrollAsync(int month, int year)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Month", month); 
            parameters.Add("@Year", year);

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                "usp_RunPayroll",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<PayrollResponseDto>>
       GetPayrollAsync(int month, int year)
        {
            const string query = @"
        SELECT
            pd.PayrollRunId,
            pd.EmployeeId,
            e.EmployeeName,
            pd.BasicSalary,
            pd.WorkingDays,
            pd.DaysPresent,
            pd.GrossPay,
            pd.PFDeduction,
            pd.ProfessionalTax,
            pd.NetPay
        FROM PayrollRuns pr
        INNER JOIN PayrollDetails pd
            ON pr.PayrollRunId = pd.PayrollRunId
        INNER JOIN Employees e
            ON pd.EmployeeId = e.EmployeeId
        WHERE pr.Month = @Month
        AND pr.Year = @Year";

            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<PayrollResponseDto>(
                query,
                new
                {
                    Month = month,
                    Year = year
                });
        }


        public async Task<PayslipDto?>
    GetPayslipAsync(int runId, int employeeId)
        {
            const string query = @"
        SELECT
            pd.PayrollRunId,
            pd.EmployeeId,
            e.EmployeeName,
            pd.BasicSalary,
            pd.WorkingDays,
            pd.DaysPresent,
            pd.GrossPay,
            pd.PFDeduction,
            pd.ProfessionalTax,
            pd.NetPay
        FROM PayrollDetails pd
        INNER JOIN Employees e
            ON pd.EmployeeId = e.EmployeeId
        WHERE pd.PayrollRunId = @RunId
        AND pd.EmployeeId = @EmployeeId";

            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<PayslipDto>(
                query,
                new
                {
                    RunId = runId,
                    EmployeeId = employeeId
                });
        }

        public async Task<bool> AttendanceExistsAsync(int month, int year)
        {
            const string query = @"
        SELECT COUNT(1)
        FROM Attendance
        WHERE Month = @Month
        AND Year = @Year";

            using var connection = _context.CreateConnection();

            var count = await connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    Month = month,
                    Year = year
                });

            return count > 0;
        }


    }
}
