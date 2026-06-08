using HRPayroll.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRPayroll.Core.Interfaces.Repositories
{
    public interface IPayrollRepository
    {
        Task RunPayrollAsync(int month, int year);

        Task<IEnumerable<PayrollResponseDto>>
            GetPayrollAsync(int month, int year);

        Task<PayslipDto?> GetPayslipAsync(int runId, int employeeId);

        Task<bool> AttendanceExistsAsync(int month, int year);
    }
}
