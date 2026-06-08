using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRPayroll.Core.DTOs
{
    public class PayrollResponseDto
    {
        public int EmployeeId { get; set; }

        public int PayrollRunId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public decimal BasicSalary { get; set; }

        public int WorkingDays { get; set; }

        public int DaysPresent { get; set; }

        public decimal GrossPay { get; set; }

        public decimal PFDeduction { get; set; }

        public decimal ProfessionalTax { get; set; }

        public decimal NetPay { get; set; }
    }
}
