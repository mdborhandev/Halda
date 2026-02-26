using Halda.Core.Enums;

namespace Halda.Core.DTO.Attendance
{
    public class EmpListResponseWithWeekdaysDTO
    {

        public string Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmpFullName { get; set; } = string.Empty;
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? PhotoPath { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EpfNo { get; set; }
        public string? EmployeeType { get; set; }
        public string? FingerId { get; set; }
        public string? OldFingerId { get; set; }
        public string? JoiningDate { get; set; }
        public string? Nationality { get; set; }
        public string? BloodGroup { get; set; }
        public string? Gender { get; set; }
        public string? Religion { get; set; }
        public string? MeritalStatus { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? SecondaryEmail { get; set; } = string.Empty;
        public string? DOB { get; set; }
        public string? NID { get; set; }
        public string? EmpUserId { get; set; }
        public string? PassportNumber { get; set; }
        public string? PassportIssueDate { get; set; }
        public string? PrimaryMNo { get; set; }
        public string? SecMNo { get; set; }
        public string? EmergencyContact { get; set; }
        public string? DepartmentId { get; set; }
        public string? DesignationId { get; set; }
        public string? DesigName { get; set; }
        public string? DeptName { get; set; }
        public string? SecName { get; set; }
        public string? SectionId { get; set; }
        public string? LineId { get; set; }
        public string? LineName { get; set; }
        public string? FloorId { get; set; }
        public string? FloorName { get; set; }
        public bool? IsActive { get; set; }
        public string? Location { get; set; }
        public string? EmpSkill { get; set; }
        public string? UnitId { get; set; }
        public string? UnitName { get; set; }
        public string? IncrementDate { get; set; }
        public string? ConfirmationDate { get; set; }
        public string? PromotionDate { get; set; }
        public string? ShiftId { get; set; }
        public string? ShiftName { get; set; }
        public string? SubSectionId { get; set; }
        public string? SubSectionName { get; set; }
        public string? CardNo { get; set; }
        public string? Rate { get; set; }
        public string? JobTitle { get; set; }
        public bool? IsExpat { get; set; }
        public string? EmpStatus { get; set; }
        public string? Nickname { get; set; }
        public string? ParentEmployeeId { get; set; }
        public string? ParentEmployeeName { get; set; }
        public string? ProbationEndDate { get; set; }
        public string? Title { get; set; }
        public string? Region { get; set; }
        public string? FullNameAsNid { get; set; }
        public string? ReleaseDate { get; set; }
        public string Sat { get; set; } // Saturday
        public string Sun { get; set; } // Sunday
        public string Mon { get; set; } // Monday
        public string Tue { get; set; } // Tuesday
        public string Wed { get; set; } // Wednesday
        public string Thu { get; set; } // Thursday
        public string Fri { get; set; } // Friday
    }
}