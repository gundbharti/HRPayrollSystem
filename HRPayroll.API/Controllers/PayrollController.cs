using HRPayroll.Core.DTOs;
using HRPayroll.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRPayroll.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        [HttpPost("run")]
        public async Task<IActionResult> RunPayroll(
            [FromBody] RunPayrollRequestDto request)
        {

            await _payrollService.RunPayrollAsync(request);

            return StatusCode(201,
                new
                {
                    message = "Payroll generated successfully."
                });

        }

        [HttpGet("{month:int}/{year:int}")]
        public async Task<IActionResult> GetPayroll(
            int month,
            int year)
        {
            var payroll =
                await _payrollService.GetPayrollAsync(month, year);

            if (!payroll.Any())
            {
                return NotFound();
            }

            return Ok(payroll);
        }

        [HttpGet("{runId:int}/slip/{employeeId:int}")]
        public async Task<IActionResult> GetPayslip(
            int runId,
            int employeeId)
        {
            var payslip =
                await _payrollService.GetPayslipAsync(
                    runId,
                    employeeId);

            if (payslip is null)
            {
                return NotFound();
            }

            return Ok(payslip);
        }
    }
}
