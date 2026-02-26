using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Report
{
    public class ReportTemplate : BaseModel
    {
        [Required]
        [Display(Name = "Template Name")]
        public string? TemplateName { get; set; }
        [Required]
        public string? ReportType { get; set; }
        [Required]
        public string? TemplateCode { get; set; }

        [ForeignKey("ReportGroup")]
        public string? GroupId { get; set; }
        public virtual ReportGroupModel? ReportGroup { get; set; }
        public bool IsActive { get; set; }
        public string? PageSetting { get; set; } 
    }
}
