using Halda.Core.Models.Attendance;
using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class Employee : BaseModel
    {
        public string? FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? EmpFullName { get; set; } = string.Empty;
        public string? FatherName { get; set; } = string.Empty;
        public string? MotherName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; }
        public string? EpfNo { get; set; }
        public string? EmployeeType { get; set; }
        public string? PhotoPath { get; set; }
        public byte[]? EmpPhoto { get; set; }
        public string? EmpFileExtension { get; set; }
        public string? FingerId { get; set; }
        public string? OldFingerId { get; set; }
        public DateTime? JoiningDate { get; set; }
        public DateTime? DOB { get; set; }
        public string? Gender { get; set; } = string.Empty;
        public string? Religion { get; set; } = string.Empty;
        public string? MeritalStatus { get; set; } = string.Empty;
        public string? Nationality { get; set; } = string.Empty;
        public string? NID { get; set; } = string.Empty;
        public string? PassportNumber { get; set; } = string.Empty;
        public DateTime? PassportIssueDate { get; set; }
        public string? PrimaryMNo { get; set; } = string.Empty;
        public string? SecMNo { get; set; } = string.Empty;
        public string? EmergencyContact { get; set; } = string.Empty;
        public string? PrimaryEmail { get; set; } = string.Empty;
        public string? SecondaryEmail { get; set; } = string.Empty;
        public int? SalaryProfileId { get; set; }
        public string? BloodGroup { get; set; } = string.Empty;
        public string? DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
        public string? DesignationId { get; set; }
        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }
        public string? SectionId { get; set; }
        [ForeignKey("SectionId")]
        public Section? Section { get; set; }
        public string? LineId { get; set; }
        [ForeignKey("LineId")]
        public Line? Line { get; set; }
        public string? FloorId { get; set; }
        [ForeignKey("FloorId")]
        public Floor? Floor { get; set; }
        public bool IsActive { get; set; } = true;
        /// <summary>
        ///  this property match with chitra
        /// </summary>
        [StringLength(40)]
        public string? EmpUserId { get; set; }
        public string? JobTitle { get; set; }
        public string? Location { get; set; }
        public string? EmpSkill { get; set; }

        public string? UnitId { get; set; }
        [ForeignKey("UnitId")]
        public Unit? Unit { get; set; }

        public string? CardNo { get; set; }
        public string? Rate { get; set; }
        public DateTime? IncrementDate { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? PromotionDate { get; set; }
        public string? ShiftId { get; set; }
        [ForeignKey("ShiftId")]
        public Shift? Shift { get; set; }
        public string? SubSectionId { get; set; }
        [ForeignKey("SubSectionId")]
        public SubSection? SubSection { get; set; }
        public bool IsExpat { get; set; } = true;

        public virtual EmployeeBank? EmployeeBank { get; set; }

        public string? Nickname { get; set; }
        public string? EmpStatus { get; set; }
        public string? ParentEmployeeId { get; set; }
        public DateTime? ProbationEndDate { get; set; }
        public string? Title { get; set; }
        public string? Region { get; set; }
        public string? FullNameAsNid { get; set; }
        public DateTime? ReleaseDate { get; set; }



    }

    public class EmpContractPeriod : BaseModel
    {
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
        public string? ContractPeriod { get; set; }
        public string? Status { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public string? Attachments { get; set; }
    }

    public class EmpContractPeriodDto
    {
        public string EmployeeId { get; set; }
        public string? ContractPeriod { get; set; }
        public string? Status { get; set; }
        public DateTime? ContractStartDate { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public IFormFile? Attachments { get; set; }  // For file upload

        // Optionally, if you want to store the file path or URL:
        public string? AttachmentsUrl { get; set; }  // Store the file's URL after upload (optional)

    }

}
