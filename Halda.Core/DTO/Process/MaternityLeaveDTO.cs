using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO
{
    public class MaternityLeaveDTO
    {
        public string EmployeeName { get; set; }
        public string EmpCode { get; set; }
        public string DesignationName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public int AllowedLeaveDays { get; set; }
        public int SalaryPeriodMonths { get; set; }
        public SalaryType SalaryType { get; set; }
        public bool FirstPaymentStatus { get; set; }
        public bool FinalPaymentStatus { get; set; }
        public string PaymentType { get; set; }
        public bool NoPay { get; set; }
        public bool IsApproved { get; set; }
        public decimal NetPayable { get; set; }
        public decimal FirstPayment { get; set; }
        public decimal FinalPayment { get; set; }
        public decimal TotalAmount { get; set; }
        public string Remarks { get; set; }
    }

    public class MaternityLeaveRequestDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateTime AppliedDate { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays { get; set; }
        public string Status { get; set; }
        public string LeaveTypeName { get; set; }
        public int MaternityProcessType { get; set; } // Now only 1 or 2
    }
}
