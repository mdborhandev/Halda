using Halda.Core.Models.Performance;

using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Performance
{
    public class CompetencyTemplateDto
    {
        public string? Id { get; set; }
        public string DesignationId { get; set; }
        public string CompetencyName { get; set; }
        public string? Description { get; set; }
        public decimal? Weightage { get; set; }
        public string? ExpectedLevel { get; set; }
        public string? ExpectedLevelText { get; set; }
        public string AppraisalCycleId { get; set; }
        public string? AdminDocuments { get; set; }
        public string? AdminRemarks { get; set; }
        public IFormFile? DocumentFile { get; set; }
        public string AdminExpectation { get; set; }
    }

    public class DesignationCompetencyTemplateViewModel
    {
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public List<CompetencyTemplateViewModel> CompetencyTemplate { get; set; }
    }

    public class CompetencyTemplateViewModel
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public string CompetencyName { get; set; }
        public string Description { get; set; }
        public decimal Weightage { get; set; }
        public string ExpectedLevel { get; set; }
        public string ExpectedLevelText { get; set; }
        public string AppraisalCycleId { get; set; }
        public string AppraisalCycleName { get; set; }
        public string AdminDocuments { get; set; }
        public string AdminRemarks { get; set; }
    }
    public class CompetencyTemplateListDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }
    public class SaveCompetencyTemplatesModel
    {
        public List<CompetencyTemplateDto> competencyTemplates { get; set; }
        public string mode { get; set; }
    }
}
