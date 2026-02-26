using Halda.Core.Enums;
using Halda.Core.Models;
using Halda.Core.Models.Onboarding;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.DTO.Onboarding
{
    public class EmpListResponseDTO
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
    }

    public class EmployeeJobInfoDTO
    {
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeType { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? Location { get; set; }
        public string? DesignationId { get; set; }
        public string? DepartmentId { get; set; }
        public string? Gender { get; set; }
    }


    public class EmployeeBankDTO : BaseModel
    {
        public AccountType? AccType { get; set; }
        public string? AccTypeText { get; set; }
        public string? AccHolderName { get; set; }
        public string? AccNumber { get; set; }
        public string? ReAccNumber { get; set; }
        public string? BankName { get; set; }
        public string? BankNumber { get; set; }
        public string? RoutingNumber { get; set; }
        public string? BranchName { get; set; }
        public string? ExpiryDate { get; set; }
        public string? CVV { get; set; }
        public string? EmployeeId { get; set; }

    }

    public class EmployeeTaxsDTO : BaseModel
    {
        public string? TaxYear { get; set; }
        public string? Name { get; set; }
        public bool? ReturnSubmit { get; set; }
        public string? ReturnSubmitDate { get; set; }
        public string? AcknowledgmentSlipRecDate { get; set; }
        public bool? TaxCertificateReceive { get; set; }
        public bool? TaxExtension { get; set; }
        public string? EmployeeId { get; set; }


    }

    public class EmpDocumentDTO : BaseModel
    {
        public string? Type { get; set; }
        public string? DocPath { get; set; }
        public string? EmployeeId { get; set; }
    }

    public class EmployeeDocumentViewModel
    {
        public string? UpdateId { get; set; }
        public List<string>? Types { get; set; }
        public List<string>? Declarations { get; set; }
        public string? Declaration { get; set; }
        public List<IFormFile>? Files { get; set; }
    }

    public class EmployeeChecklistGroupedViewModel
    {
        public string EmployeeId { get; set; }
        public bool? OnboardingComplete { get; set; }
        public string EmployeeName { get; set; }
        public List<TitleEmployeeChecklistViewModel> Titles { get; set; }
    }

    public class TitleEmployeeChecklistViewModel
    {
        public string Title { get; set; }
        public int? InDays { get; set; }
        public List<EmployeeChecklistViewModel> Tasks { get; set; }
    }

    public class EmployeeChecklistViewModel
    {
        public string Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? Title { get; set; }
        public string? Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public bool? IsDone { get; set; }
        public int? InDays { get; set; }
        public Status? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class AllowancetemplateDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string AllowanceId { get; set; }
        public string TemplateName { get; set; }  // The name of the template (e.g., "Standard", "Manager")
        public bool HasAllowance { get; set; }    // Whether the employee has this allowance
        public bool IsTemplateActive { get; set; } // Whether the allowance template is active
        public DateTime? ActivationDate { get; set; } // The activation date for the allowance
        public DateTime? DeactivationDate { get; set; } // The deactivation date for the allowance (if any)
        public string Description { get; set; }  // Description of the allowance (if any)
        public bool IsFixed { get; set; }   // ✅ Whether the allowance is fixed
        public double Amount { get; set; }  // ✅ The amount assigned for the allowance
        public string Formula { get; set; } // ✅ The calculation formula for the allowance
        public string AllowanceName { get; set; } // ✅ The calculation formula for the allowance
        public string AllowanceShortName { get; set; } // ✅ The calculation formula for the allowance
        public string? ColumnFormula { get; set; }
    }


    public class EmployeeAllowanceDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string TemplateName { get; set; }
        public bool HasAllowance { get; set; }
        public bool IsTemplateActive { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public string Description { get; set; }

        // New properties for Allowance information
        public string AllowanceName { get; set; }
        public string AllowanceShortName { get; set; }
        public string AllowanceDescription { get; set; }
        public double Amount { get; set; }
    }


    public class EmpContractPeriodDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
        public string? ContractPeriod { get; set; }
        public string? Status { get; set; }
        public string? ContractStartDate { get; set; }
        public string? ContractEndDate { get; set; }
        public string? Attachments { get; set; }
    }

    public class ExpatDocumentViewModel
    {
        public string Id { get; set; }
        public string CompanyId { get; set; }
        public string EmployeeId { get; set; }
        public string UserId { get; set; }
        public List<ExpatDocuments> ExpatDocuments { get; set; } // Match the nested array
    }


    public class ExpatDocumentDto
    {
        public string? Id { get; set; }
        public string? ExpatType { get; set; }
        public bool IsRequired { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? NoticePeriod { get; set; }
        public string? EmployeeId { get; set; }
        public string? FilePath { get; set; }
        public IFormFile? File { get; set; }
    }
    public class EmpUserListDTO
    {
        public string Id { get; set; }            
        public string EmployeeCode { get; set; }   
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmpFullName { get; set; }   
        public string Email { get; set; }
        public string Phone { get; set; }


        public string EmployeeType { get; set; }   
        public string EmpStatus { get; set; }   

       
        public string DepartmentName { get; set; }
        public string SectionName { get; set; }
        public string SubSectionName { get; set; }
        public string DesignationName { get; set; }
        public string LineName { get; set; }
        public string FloorName { get; set; }

  
        public string UserStatus { get; set; }    
    }


}
