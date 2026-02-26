using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class AppraisalEmployeeListDTO
    {
        public AppraisalStatus? Status { get; set; }
        public string Id { get; set; } = string.Empty;
        public string EmpId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string PrimaryEmail { get; set; } = string.Empty;
        public string PrimaryPhoneNumber { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string Shift { get; set; } = string.Empty;
        public string EmployeeType { get; set; } = string.Empty;
        public string FingerId { get; set; } = string.Empty;
        public string JoiningDate { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string DOB { get; set; } = string.Empty;
        public string PhotoPath { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string MotherName { get; set; } = string.Empty;
        public string EpfNo { get; set; } = string.Empty;
        public string OldFingerId { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Religion { get; set; } = string.Empty;
        public string MeritalStatus { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string NID { get; set; } = string.Empty;
        public string PassportNumber { get; set; } = string.Empty;
        public string PassportIssueDate { get; set; } = string.Empty;
        public string SecMNo { get; set; } = string.Empty;
        public string EmergencyContact { get; set; } = string.Empty;
        public string SecondaryEmail { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string EmpSkill { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public string CardNo { get; set; } = string.Empty;
        public string Rate { get; set; } = string.Empty;
        public string IncrementDate { get; set; } = string.Empty;
        public string ConfirmationDate { get; set; } = string.Empty;
        public string PromotionDate { get; set; } = string.Empty;
        public string SubSectionName { get; set; } = string.Empty;
        public bool IsExpat { get; set; }
        public string EmpUserId { get; set; } = string.Empty;
        public string Nickname { get; set; } = string.Empty;
        public string EmpStatus { get; set; } = string.Empty;
        public string ParentEmployeeId { get; set; } = string.Empty;
        public string ProbationEndDate { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string FullNameAsNid { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public string LineName { get; set; } = string.Empty;
        public string FloorName { get; set; } = string.Empty;
    }

    public class AppraisalCycleModuleDto
    {
        public string? Id { get; set; }
        public string? AppraisalCycleId { get; set; }
        public AppraisalModule? Module { get; set; }
        public double? Weightage { get; set; }
        public bool? IsInclude { get; set; }
        public bool? IsScore { get; set; }
        public string? DisplayName { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

}
