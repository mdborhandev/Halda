using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class BulkUploadValidationRequest
    {
        public string ComponentId { get; set; }
        public List<Dictionary<string, object>> Data { get; set; }
    }

    public class EmployeeSalaryComponentValidationResult
    {
        public string EmployeeCode { get; set; }
        public string EmployeeId { get; set; }
        public string Amount { get; set; }
        public string InputDate { get; set; }
        public string Remarks { get; set; }
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? JoiningDate { get; set; }
    }

    public class BulkUploadProcessRequest
    {
        public string ComponentId { get; set; }
        public string ComponentType { get; set; }
        public List<EmployeeSalaryComponentValidationResult> Records { get; set; }
    }
}
