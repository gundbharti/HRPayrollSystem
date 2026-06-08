using HRPayroll.API.Exceptions;
using HRPayroll.Core.DTOs;
using HRPayroll.Core.Interfaces.Repositories;
using HRPayroll.Core.Interfaces.Services;
using Microsoft.Data.SqlClient;

namespace HRPayroll.API.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _payrollRepository;

        public PayrollService(IPayrollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
        }

        public async Task RunPayrollAsync(
            RunPayrollRequestDto request)
        {

            if (request.Month < 1 || request.Month > 12)
            {
                throw new ArgumentException(
                    "Month must be between 1 and 12.");
            }

            var currentDate = DateTime.UtcNow;

            if (request.Year > currentDate.Year ||
               (request.Year == currentDate.Year &&
                request.Month > currentDate.Month))
            {
                throw new ArgumentException(
                    "Payroll cannot be generated for a future month.");
            }


            var attendanceExists =
             await _payrollRepository.AttendanceExistsAsync(
               request.Month,
               request.Year);

            if (!attendanceExists)
            {
                throw new ArgumentException(
                    $"No attendance data found for {request.Month}/{request.Year}.");
            }

            try
            {
                await _payrollRepository.RunPayrollAsync(
                    request.Month,
                    request.Year);
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("Payroll already exists"))
                {
                    throw new PayrollAlreadyExistsException(
                        ex.Message);
                }

                throw;
            }
        }

        public async Task<IEnumerable<PayrollResponseDto>>
            GetPayrollAsync(int month, int year)
        {
            return await _payrollRepository
                .GetPayrollAsync(month, year);
        }

        public async Task<PayslipDto?>
            GetPayslipAsync(
                int runId,
                int employeeId)
        {
            return await _payrollRepository
                .GetPayslipAsync(runId, employeeId);
        }

    }
}
