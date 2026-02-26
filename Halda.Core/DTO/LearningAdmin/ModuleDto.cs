using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.LearningAdmin
{
    public class ModuleDto
    {
        public string Id { get; set; }
        public string ModuleTitle { get; set; }
        public string ModuleDescription { get; set; }
        public List<MaterialDto> Materials { get; set; } = new List<MaterialDto>();
    }

    public class MaterialDto
    {
        public string MaterialTitle { get; set; }
        public string MaterialId { get; set; }
        public string MaterialType { get; set; } // Quiz, Video, Reading, etc.
        public string Attachment { get; set; }  // Can be a URL or file name

        public IFormFile AttachmentFile { get; set; }
        public DurationDto Duration { get; set; } = new DurationDto();
    }

}
