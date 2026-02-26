using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
        public class LoanHaltDto
        {
            public string Id { get; set; }
            public string DocPath { get; set; }
            public List<LoanHaltDocumentDto> Documents { get; set; }
        }

    public class EmployeeBasicInfo
    {
        public string EmpId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
    }

    // Updated DTO class (remove Date property)
    public class CreateLoanHaltRequestDto
    {
        public string LoanName { get; set; }
        public List<string> EmployeeIds { get; set; }
        public DateTime? Date { get; set; }
    }

    // Result class remains the same
    public class LoanHaltCreationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int CreatedCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> Messages { get; set; } = new List<string>();
    }
}
