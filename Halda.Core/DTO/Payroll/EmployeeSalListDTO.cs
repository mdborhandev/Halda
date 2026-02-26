using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class EmployeeSalListDTO
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmployeeCode { get; set; }
        public string PhotoPath { get; set; }
        public string DeptName { get; set; }
        public string DesigName { get; set; }
        public double? Earning { get; set; }
        public double? Final { get; set; }
        public double? Addition { get; set; }
        public double? Deduction { get; set; }
        public double? MaxEarning { get; set; }
    }
}
