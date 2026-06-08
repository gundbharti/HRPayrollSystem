using HRPayroll.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRPayroll.Core.Interfaces.Services
{
    public interface IPayrollService
    {
        Task RunPayrollAsync(RunPayrollRequestDto request);

        Task<IEnumerable<PayrollResponseDto>>
            GetPayrollAsync(int month, int year);

        Task<PayslipDto?>
            GetPayslipAsync(int runId, int employeeId);
    }
}
