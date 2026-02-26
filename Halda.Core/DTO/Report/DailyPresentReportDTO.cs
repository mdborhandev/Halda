using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Report
{
     public class DailyPresentReportDTO
    {
        public int? Sl { get; set; }                     // Serial number (optional for UI use)
        public string? EmpId { get; set; }               // Employee ID (text in SQL)
        public string? EmployeeCode { get; set; }        // Missing in your DTO, needed if used
        public string? Name { get; set; }                // Full name
        public string? Designation { get; set; }         
        public string? Department { get; set; }          // Missing in your DTO
        public string? Section { get; set; }             
        public string? Shift { get; set; }               
        public string? Status { get; set; }              
        public DateTime? PunchDate { get; set; }         // Optional, but useful
        public string? InTime { get; set; }              // Keep as string if from TO_CHAR('HH24:MI')
        public string? OutTime { get; set; }             // Same here
        public string? Late { get; set; }                // Format is 'HH:MM', so keep as string
        public string? OtHr { get; set; }                // Formatted as '999990.00', so string is safer
    }


}
