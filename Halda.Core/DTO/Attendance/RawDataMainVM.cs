using Halda.Core.Models;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

namespace Halda.Core.DTO.Attendance
{
    // DTO for Raw Data Main
    public class RawDataMainVM
    {
        public Guid? Id { get; set; }  // UUID as primary key
        public string? EmployeeId { get; set; }  // VARCHAR(50)
        public string? EmployeeCode { get; set; }  // VARCHAR(50)
        public string? EmployeeName { get; set; }  // VARCHAR(50)
        public Employee? Employee { get; set; }  // VARCHAR(50)
        public string? CompanyId { get; set; }  // VARCHAR(50)
        public Company? Company { get; set; }  // VARCHAR(50)
        public string? CompanyName { get; set; }  // VARCHAR(100)
        public string? CardNo { get; set; }  // VARCHAR(50)
        public string? DeviceNo { get; set; }  // VARCHAR(50)
        public DateTime? PunchDate { get; set; }  // timestamptz
        public DateTime? PunchTime { get; set; }  // timestamptz
        public DateTime? JoinDate { get; set; }  // timestamptz
        public string? MobileNo { get; set; }  // VARCHAR(50)
        public string? DesignationName { get; set; }
        public string? DesignationId { get; set; }
        public Designation? Designation { get; set; }
        public string? DepartmentName { get; set; }
        public string? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string? SectionName { get; set; }
        public string? SectionId { get; set; }
        public Section? Section { get; set; }
        public string? LineName { get; set; }
        public string? LineId { get; set; }
        public Line? Line { get; set; }
        public string? FloorName { get; set; }
        public string? FloorId { get; set; }
        public Floor? Floor { get; set; }
        public string? DataSource { get; set; }
        public string? CountryOfOrigin { get; set; }
    }
}