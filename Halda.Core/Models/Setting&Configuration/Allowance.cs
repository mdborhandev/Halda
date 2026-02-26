using Halda.Core.Models.Setting_Configuration;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class AllowanceTemplate : BaseModel
    {
        public string TemplateName { get; set; } = string.Empty;
        public string AllowanceId { get; set; } = string.Empty;
        [ForeignKey("AllowanceId")]
        public AllowanceVariable Allowance { get; set; }
        public bool IsFixed { get; set; }
        public double? Amount { get; set; } // Make Amount nullable
        public string? Formula { get; set; } // Make Formula nullable
        public string? ColumnFormula { get; set; }
        public bool IsTemplateActive { get; set; }
        public bool HasAllowance { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
    }


    public class AllowanceGroupedByType
    {
        public string TemplateName { get; set; } = string.Empty;
        public List<AllowanceTemplate> Allowances { get; set; } = new List<AllowanceTemplate>();
    }



    public class AllowanceDTO
    {
        public string AllowanceName { get; set; } = string.Empty;
        public string StaffShortName { get; set; } = string.Empty;
        public bool HasAllowance { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public bool IsFixed { get; set; }
        public double Amount { get; set; }
        public string Formula { get; set; }
    }

    public class AllowanceGroupedByTemplateDTO
    {
        public string TemplateName { get; set; } = string.Empty;
        public bool IsTemplateActive { get; set; }
        public List<AllowanceDTO> Allowances { get; set; } = new List<AllowanceDTO>();
    }

    public class SingleAllowanceTemplateGroup
    {
        public string TemplateName { get; set; }
        public List<SingleAllowanceTemplateData> Allowances { get; set; }
    }


    public class SingleAllowanceTemplateData
    {
        public string AllowanceId { get; set; }
        public double Amount { get; set; }
        public string Formula { get; set; }
        public bool IsFixed { get; set; }
        public bool IsTemplateActive { get; set; }
        public bool HasAllowance { get; set; }
        public string Description { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public string Id { get; set; }
        public string CompanyId { get; set; }
        public string UserId { get; set; }
        public string UpdateByUserId { get; set; }
        public bool IsDelete { get; set; }
        public DateTime? DateAdded { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string AllowanceName { get; set; } // For Allowance Name
    }


    public class AllowanceAssignmentModel
    {
        public string TemplateName { get; set; }
        public List<string> EmployeeIds { get; set; }
        public DateOnly? DeactivateFrom { get; set; }
        public DateOnly? DeactivateTo { get; set; }

    }

}
