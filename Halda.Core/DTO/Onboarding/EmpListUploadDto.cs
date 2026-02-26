namespace Halda.Core.DTO.Onboarding
{
    public class EmpListUploadDto
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmpFullName { get; set; } = string.Empty;
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EpfNo { get; set; }
        public string? EmployeeType { get; set; }
        public string? FingerId { get; set; }
        public string? OldFingerId { get; set; }
        public string? Gender { get; set; }
        public string? Religion { get; set; }
        public string? MeritalStatus { get; set; }
        public string? Nationality { get; set; }
        public string? NID { get; set; }
        public string? PassportNumber { get; set; }
        public string? PrimaryMNo { get; set; }
        public string? SecMNo { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PrimaryEmail { get; set; }
        public string? SecondaryEmail { get; set; } = string.Empty;
        public string? BloodGroup { get; set; }
        public DateTime? JoiningDate { get; set; }
        public DateTime? DOB { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public DateTime? IncrementDate { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? PromotionDate { get; set; }
        public int? SalaryProfileId { get; set; }

        public string? Department { get; set; }
        public string? DepartmentId { get; set; }


        // Additional fields from Employee model

        public string? JobTitle { get; set; }
        public string? Location { get; set; }
        public string? EmpSkill { get; set; }
        public string? CardNo { get; set; }
        public string? Rate { get; set; }

        public string? Designation { get; set; }
        public string? Section { get; set; }
        public string? Line { get; set; }
        public string? Floor { get; set; }
        public string? Unit { get; set; }
        public string? Shift { get; set; }
        public string? SubSection { get; set; }

        public string? DesignationId { get; set; }
        public string? SectionId { get; set; }
        public string? LineId { get; set; }
        public string? FloorId { get; set; }
        public string? UnitId { get; set; }
        public string? ShiftId { get; set; }
        public string? SubSectionId { get; set; }
        public bool? IsActive { get; set; } = true;
        public bool? IsExpat { get; set; } = true;
        public string? EmpStatus { get; set; }
        public string? ParentEmployeeName { get; set; }
        public string? Nickname { get; set; }
        public DateTime? ProbationEndDate { get; set; }

        public string? Title { get; set; }
        public string? Region { get; set; }
        public string? FullNameAsNid { get; set; }

        public DateTime? ReleaseDate { get; set; }
    }

}
