using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Setting_Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
    public class EmpHrEmail:BaseModel
    {
        public string? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public string? HRId { get; set; }
        [ForeignKey("HRId")]
        public Employee? HR { get; set; }

        public string? Emails { get; set; }

    }

    public class EmployeeHrEmailDeleteDTO
    {
        public string EmployeeId { get; set; }
    }

    public class EmployeeHrAssignmentDTO
    {
        public string EmployeeId { get; set; }
        public List<string> HrEmployeeIds { get; set; }
    }

    public class HrEmployeeSelectionDTO
    {
        public string HrId { get; set; }
        public string HrName { get; set; }
        public string HrEmployeeCode { get; set; }
        public string HrDepartment { get; set; }
        public string HrDesignation { get; set; }
    }

    public class EmployeeHrEmailResponseDTO
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public string PhotoPath { get; set; }
        public List<HrEmployeeSelectionDTO> HrEmployees { get; set; }
        public DateTime DateAdded { get; set; }
    }


}
