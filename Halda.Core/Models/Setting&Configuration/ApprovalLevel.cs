using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class ApprovalLevel : BaseModel
    {
        public int LevelOrder { get; set; }
        public string? Description { get; set; }

        public string? ApproverId { get; set; }
        [ForeignKey("ApproverId")]
        public Employee? Approver { get; set; }

        public string? ApprovalType { get; set; }

        public string? AssociatedId { get; set; }
        public string? AssociatedType { get; set; }
        public string? AssociatedName { get; set; }
        public string? ApprovalStepName { get; set; }
    }

    public class SubApprovalLevel : BaseModel
    {
        public string? ApprovalType { get; set; }
        public string? ApproverId { get; set; }
        public string? EmployeeId { get; set; }
        public int LevelOrder { get; set; }
        public string? AssociatedType { get; set; }
        public string? ApprovalStepName { get; set; }
        public string? AssociatedId { get; set; }
    }

    public class SubApprovalLevelDto
    {
        public string? ApprovalType { get; set; }
        public string? ApproverId { get; set; }
        public string? EmployeeId { get; set; }
        public int LevelOrder { get; set; }
        public string? ApprovalStepName { get; set; }
        public string? CompanyId { get; set; }
    }

    public class SubApprovalLevelViewDto
    {
        public string Id { get; set; }
        public string? ApprovalType { get; set; }
        public string? AssociatedType { get; set; }
        public string? AssociatedId { get; set; } // Added AssociatedId
        public string? EmployeeId { get; set; }
        public string? ApproverId { get; set; }
        public string? CompanyId { get; set; }
        public string? ApprovalStepName { get; set; }
        public bool IsDelete { get; set; }
        public int LevelOrder { get; set; }
        public string? LevelOrderText { get; set; }
        // Employee info
        public string? EmployeeCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmployeeDepartment { get; set; }
        public string? EmployeeDesignation { get; set; }
        public string? EmployeePhotoPath { get; set; }
        // Approver info
        public string? ApproverEmployeeCode { get; set; }
        public string? ApproverFirstName { get; set; }
        public string? ApproverLastName { get; set; }
        public string? ApproverDepartment { get; set; }
        public string? ApproverDesignation { get; set; }
        public string? ApproverPhotoPath { get; set; }
    }

    public class ApprovalLevelDto
    {
        public string? ApprovalType { get; set; }
        public string? ApproverId { get; set; }
        public string? AssociatedId { get; set; }
        public string? AssociatedType { get; set; }
        public string? AssociatedName { get; set; }
        public int LevelOrder { get; set; }
    }


    public class GETApprovalLevelDTO
    {
        public string? Id { get; set; }
        public int LevelOrder { get; set; }
        public string? LevelOrderText { get; set; }
        public string? Description { get; set; }
        public string? ApproverName { get; set; }  // Concatenated FirstName and LastName
        public string? ApprovalType { get; set; }
        public string? AssociatedId { get; set; }
        public string? AssociatedType { get; set; }
        public string? AssociatedName { get; set; }
        public string? ApprovalStepName { get; set; }
    }

    public class ApprovalActionRequest
    {
        public string TableValueId { get; set; }
        public int Status { get; set; }  // 2 = Approved, 3 = Rejected
        public string? ApproverId { get; set; }
        public string? Remarks { get; set; }
    }


    public class EmployeeSubApprovalLevelApproverDto
    {
        public string ApproverId { get; set; } = string.Empty;
        public int LevelOrder { get; set; }
        public string ApprovalStepName { get; set; } = string.Empty;
        public string ApproverFullName { get; set; } = string.Empty; // FirstName + LastName
    }

    public class EmployeeSubApprovalLevelResponseDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeFullName { get; set; } = string.Empty; // FirstName + LastName
        public string ApprovalType { get; set; } = string.Empty;
        public string AssociatedType { get; set; } = string.Empty;
        public string? AssociatedId { get; set; }
        public List<EmployeeSubApprovalLevelApproverDto> Approvers { get; set; } = new();
    }

    public class DeleteSubApprovalDto
    {
        public string ApprovalType { get; set; }
        public string EmployeeId { get; set; }
        public string ApproverId { get; set; }
        public string AssociatedType { get; set; }
    }

    public class SubApprovalLevelList
    {
        public int? Id { get; set; }
        public string? ApprovalType { get; set; }
        public string? ApproverEmployeeCode { get; set; }
        public string? EmployeeCode { get; set; }
        public int LevelOrder { get; set; }
        public string? AssociatedType { get; set; } // Included in DTO
        public string? ApprovalStepName { get; set; }
    }
}


