using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Attendance
{
    // This class is used for uploading shift adjustments in the attendance system.
    public class ShiftAdjustUploadDto
    {
        public string? FirstName { get; set; }// First name of the employee
        public string? LastName { get; set; }// Last name of the employee
        public string? EmployeeCode { get; set; }// Unique code for the employee
        public DateTime? FromDate { get; set; }// Start date for the shift adjustment
        public DateTime? ToDate { get; set; }// End date for the shift adjustment
        public string? ShiftName { get; set; }// Name of the shift to be adjusted
    }
}