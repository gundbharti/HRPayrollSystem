using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRPayroll.Core.DTOs
{
    public class RunPayrollRequestDto
    {
        public int Month { get; set; }

        public int Year { get; set; }
    }
}
