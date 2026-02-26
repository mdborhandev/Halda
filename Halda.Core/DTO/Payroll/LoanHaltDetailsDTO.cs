using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Payroll
{
    public class LoanHaltApprovalRequest
    {
        public string TableValueId { get; set; }  // Unique identifier for the halted loan entry
        public int Status { get; set; }           // Approval status (e.g., Approved, Rejected)
    }

    public class LoanHaltDetailsDTO
    {
        public string Id { get; set; }                 // Unique identifier for the loan halt
        public string EmpCode { get; set; }            // Employee code
        public string EmpName { get; set; }            // Employee name
        public string PhotoPath { get; set; }          // Path to employee photo
        public string Department { get; set; }         // Department name
        public string Designation { get; set; }        // Designation name
        public string LoanName { get; set; }           // Name of the loan
        public decimal LoanAmount { get; set; }        // Total loan amount
        public DateTime? LoanProcessDate { get; set; } // Date when loan was processed
        public string DocPath { get; set; }            // Document path for related files
        public int Status { get; set; }                // Status of the loan halt (e.g., Pending, Approved)
        public string Remarks { get; set; }            // Remarks on the loan halt

        // Optional metadata for filtering or grouping
        public string DepartmentId { get; set; }
        public string DesignationId { get; set; }
        public string UnitId { get; set; }
        public string LineId { get; set; }
        public string FloorId { get; set; }
    }
}
