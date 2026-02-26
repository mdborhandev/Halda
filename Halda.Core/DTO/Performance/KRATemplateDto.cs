using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;

using Microsoft.AspNetCore.Http;

namespace Halda.Core.DTO.Performance
{

    public class KRATemplateDto
    {
        public string? Id { get; set; }
        public string? KRAId { get; set; } // Only the ID is sent from the client
        public string? Name { get; set; }
        public decimal? Weightage { get; set; }
        public string? DesignationId { get; set; }
        public string? AdminExpectation { get; set; } 
        public string? AdminDocuments { get; set; }
        public IFormFile? DocumentFile { get; set; }

    }
    public class KRATemplateViewModel
    {
        public string Id { get; set; }
        public string KRAId { get; set; }
        public string? Name { get; set; } // KRA Name
        public decimal? Weightage { get; set; }
        public string DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public string? AdminDocuments { get; set; }
        public string? AdminExpectation { get; set; }
        public string? AdminExpectationText { get; set; }
        public string? FilePath { get; set; }
    }
    public class DesignationKRATemplateViewModel
    {
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public List<KRATemplateViewModel> KRATemplate { get; set; }
    }
    public class SaveKRATemplatesModel
    {
        public List<KRATemplateDto> kraTemplates { get; set; }
        public string mode { get; set; }
    }

}
