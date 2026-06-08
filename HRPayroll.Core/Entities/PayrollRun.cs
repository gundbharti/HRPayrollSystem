using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRPayroll.Core.Entities
{
    public class PayrollRun
    {
        public int PayrollRunId { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public DateTime RunDate { get; set; }

        public bool IsFinalized { get; set; }
    }
}
