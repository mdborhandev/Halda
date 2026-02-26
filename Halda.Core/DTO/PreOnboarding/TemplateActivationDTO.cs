using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.PreOnboarding
{
    public class TemplateActivationDTO
    {
        public string? TemplateId { get; set; }
        public string? Remarks { get; set; }
        public string? Purpose { get; set; }
        public bool IsActive { get; set; }
        public DateOnly? EffectiveFrom { get; set; }
        public IFormFile? File { get; set; }
        public string? FilePath { get; set; }
    }
}
