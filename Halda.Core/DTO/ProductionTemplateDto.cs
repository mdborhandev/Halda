using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Performance
{
    public class ProductionTemplateDto
    {
        public string Id { get; set; }
        public string DesignationID { get; set; }
        public string? ProductionItem { get; set; }
        public string? UnitType { get; set; }
        public decimal? Weightage { get; set; }
        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
        public string? AdminDocuments { get; set; }
        public IFormFile? DocumentFile { get; set; }
        public string? AppraisalCycleID { get; set; }
    }

    public class ProductionRecordDto
    {
        public string? Id { get; set; }
        public string EmpID { get; set; }
        public string ProductionItem { get; set; }
        public decimal Weightage { get; set; }
        public string? UnitType { get; set; }
        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
        public string? AdminDocuments { get; set; }
        public string? UserDocuments { get; set; }
        public decimal? AchievementPercentage { get; set; }
        public string? AdminRemarks { get; set; }
        public string? EmployeeComments { get; set; }
    }

    public class DesignationProductionTemplateViewModel
    {
        public string DesignationID { get; set; }
        public string DesignationName { get; set; }
        public List<ProductionTemplateViewModel> ProductionTemplates { get; set; }
    }

    public class ProductionTemplateViewModel
    {
        public string Id { get; set; }
        public string DesignationID { get; set; }
        public string DesignationName { get; set; }
        public string? ProductionItem { get; set; }
        public string? UnitType { get; set; }
        public decimal? Weightage { get; set; }
        public int? TargetUnits { get; set; }
        public decimal? TargetEfficiency { get; set; }
        public int? UnitsProduced { get; set; }
        public decimal? EfficiencyRate { get; set; }
        public string? Remarks { get; set; }
        public string? AppraisalCycleID { get; set; }
        public string AppraisalCycleName { get; set; }
        public string? AdminDocuments { get; set; }

    }
    public class ProductionTemplateListDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }
    public class SaveProductionTemplatesModel
    {
        public List<ProductionTemplateDto> productionTemplates { get; set; }
        public string mode { get; set; }
    }
}