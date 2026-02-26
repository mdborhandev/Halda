using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class IncrementDeleteConfirmationDTO
    {
        public string IncrementId { get; set; }
        public Dictionary<string, double> CalculatedValues { get; set; }
    }
}
