using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Performance
{
    public class KPITemplateDto
    {
        public string? Id { get; set; }
        public string? KPIId { get; set; }
        public string? KRAId { get; set; }
        public string? Unit { get; set; } // Added Unit field
        public string? DesignationId { get; set; }
        public decimal? Weightage { get; set; }
        public decimal? DefaultTarget { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AdminDocuments { get; set; }
        public string? AdminComments { get; set; }
        public IFormFile? DocumentFile { get; set; }


    }
    public class KPITemplateViewModel
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public Designation? Designation { get; set; }
        public string? KRAId { get; set; }
        public KRAMaster? KRA { get; set; }
        public string? KRAName { get; set; }
        public string? KPIId { get; set; }
        public KPIMaster? KPI { get; set; }
        public string? Name { get; set; }
        public string? Unit { get; set; }
        public string? AppraisalCycleId { get; set; }
        public string? AppraisalCycleName { get; set; }
        public decimal? Weightage { get; set; }
        public decimal? DefaultTarget { get; set; }
        public AppraisalCycle? AppraisalCycle { get; set; }
        public string? AdminDocuments { get; set; }
        public string? AdminComments { get; set; }
    }
    public class DesignationKPITemplateViewModel
    {
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public List<KPITemplateViewModel> KPITemplates { get; set; }
    }
    public class SaveKPITemplatesModel
    {
        public List<KPITemplateDto> kPITemplates { get; set; }
        public string mode { get; set; }
    }

}
