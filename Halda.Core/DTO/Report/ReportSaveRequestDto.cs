using Halda.Core.Models.Report;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Report
{
    public class ReportSaveRequestDto
    {
        public string? Id { get; set; }
        [Required]        
        public string? TemplateName { get; set; }
        [Required]
        public string? ReportType { get; set; }
        [Required]
        public string? TemplateCode { get; set; }
        public string? PageSetting { get; set; } = "A4";
    }
}
