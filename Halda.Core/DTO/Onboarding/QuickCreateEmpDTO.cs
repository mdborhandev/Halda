using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Onboarding
{
    public class QuickCreateEmpDTO
    {
        public string? Id { get; set; } = string.Empty;
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; }
        public string? EmployeeType { get; set; }
        public string? FingerId { get; set; }
        public DateTime? JoiningDate { get; set; }
        public DateTime DOB { get; set; }
        public string? Gender { get; set; } = string.Empty;
        public string? Religion { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        public string? DesignationId { get; set; }
        public string? SectionId { get; set; }
        public string? LineId { get; set; }
        public string? FloorId { get; set; }
        public string? ShiftId { get; set; }

    }
}
