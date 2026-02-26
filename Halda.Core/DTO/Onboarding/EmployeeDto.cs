using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Onboarding
{
    public class EmployeeDto
    {
        public string Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public DateTime? DOB { get; set; }
        public string? DOBText { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? Gender { get; set; }
        public string? Name { get; set; }
        public string? Department { get; set; }
        public string? DepartmentId { get; set; }
        public string? Designation { get; set; }
        public string? DesignationId { get; set; }
        public string? Shift { get; set; }
        public string? ShiftId { get; set; }
        public string? Section { get; set; }
        public string? SectionId { get; set; }
        public string? Unit { get; set; }   
        public string? UnitId { get; set; }
        public string? Floor { get; set; }
        public string? FloorId { get; set; }
        public string? Line { get; set; }
        public string? LineId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeType { get; set; } 
        public string? Religion { get; set; }
        public string? MeritalStatus { get; set; }
        public string? Nationality { get; set; }
        public string? NID { get; set; } // National ID
        public string? PassportNumber { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? PassportIssueDateText { get; set; }
        public string? PrimaryMNo { get; set; }
        public string? SecMNo { get; set; }
        public bool? IsActive { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PhotoPath { get; set; }
        public IFormFile? Photo { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? BloodGroup { get; set; }
        public string? EmpSkill { get; set; }
        public string ? EmployeeStatus { get; set; } // Active, Inactive, Probation, etc.
    }

    public class PaginatedEmployeeResultDTO
    {
        public List<EmployeeDto> Employees { get; set; }
        public int TotalRecordCount { get; set; }
        public int PageCount { get; set; }
        public int PageNo { get; set; }
        public int PageSize { get; set; }
    }

    public class MEmployeeDto
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public DateTime DOB { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? Gender { get; set; }
        public string? Name { get; set; }
        public string? Department { get; set; }
        public string? DepartmentId { get; set; }
        public string? Designation { get; set; }
        public string? DesignationId { get; set; }
        public string? Shift { get; set; }
        public string? ShiftId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? Religion { get; set; }
        public string? MeritalStatus { get; set; }
        public string? Nationality { get; set; }
        public string? NID { get; set; } // National ID
        public string? PassportNumber { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? PrimaryMNo { get; set; }
        public string? SecMNo { get; set; }
        public bool? IsActive { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PhotoPath { get; set; }
        public string? EmpPhoto { get; set; }
        public IFormFile? Photo { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? BloodGroup { get; set; }
        public string? FingerId { get; set; }
        public string? EmployeeType { get; set; }
    }


}
