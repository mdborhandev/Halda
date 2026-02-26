using Halda.Core.Models.Attendance;
using Halda.Core.Models.Onboarding;
using System.Security.Cryptography;

namespace Halda.Core.DTO.Attendance
{
    
    public class EmpLeaveBalanceDTO
    {
        public string EmpId { get; set; } = string.Empty;
        public string EmpName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Emptype { get; set; } = string.Empty;
        public string EmpStatus { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;
        public string JoiningDate { get; set; } = string.Empty;
        public string ConfirmationDate { get; set; } = string.Empty;
        public List<EmpBalanceList> LeaveBalances { get; set; } = new List<EmpBalanceList>();
    }

    public class EmpBalanceList
    {
        public string LeaveId { get; set; } = string.Empty;
        public string LeaveName { get; set; } = string.Empty;
        public double Available { get; set; }
        public double Balance { get; set; }
        public double Used { get; set; }
        public string EmpId { get; set; } = string.Empty;
    }
    public class EmpBalanceListResponse
    {
        public List<EmpLeaveBalanceDTO> Data { get; set; }=new List<EmpLeaveBalanceDTO>();
        public int  Count { get; set; }
    }
    public class EmpBalanceRequest
    {
        public int Year { get; set; }
        public string? CompanyId { get; set; }
        public string? SearchQuery { get; set; }
        public int pageSize { get; set; } = 10;
        public int pageNumber { get; set; } = 1;
        public string? EmpId { get; set; }
        public string? DesignationId { get; set; }
        public string? DepartmentId { get; set; }
        public string? SectionId { get; set; }
        public string? LineId { get; set; }
        public string? FloorId { get; set; }
        
    }
}
