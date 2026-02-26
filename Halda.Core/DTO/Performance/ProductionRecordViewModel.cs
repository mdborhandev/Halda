using Halda.Core.Enums;

using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Performance
{
    public class ProductionRecordViewModel
    {
        public string? Id { get; set; }
        public string? EmployeeId { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
        public string? ProductionItem { get; set; }
        public string? UnitType { get; set; }
        public decimal Weightage { get; set; }
        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
        public string? AdminDocument { get; set; } // Changed from AdminDocuments
        public string? UserDocument { get; set; } // Changed from UserDocuments
        public string? EmployeeComments { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string? AdminRemarks { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }

    }

    public class ProductionRecordSaveDto
    {
        public string? AppraisalCycleId { get; set; }
        public string? EmpId { get; set; }
        public List<ProductionRecordItemDto> Records { get; set; } = new List<ProductionRecordItemDto>();
    }

    public class ProductionRecordItemDto
    {
        public string? Id { get; set; }
        public string? ProductionItem { get; set; }
        public string? UnitType { get; set; }
        public decimal Weightage { get; set; }
        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
        public string? AdminDocument { get; set; } // Changed from AdminDocuments
        public IFormFile? AdminDocumentFile { get; set; } // Changed from AdminDocumentsFile
        public string? UserDocument { get; set; } // Changed from UserDocuments
        public IFormFile? UserDocumentFile { get; set; } // Changed from UserDocumentsFile
        public string? EmployeeComments { get; set; }
        public string? AdminRemarks { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public AppraisalStatus? Status { get; set; }
        public decimal? Empscore { get; set; }

    }
}
