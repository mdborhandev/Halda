using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Setting_Configuration
{
    public class ExpatDocumentTemplate: BaseModel
    {
        public Designation? Designation { get; set; }
        public string? DesignationId { get; set; }
        public string? DocumentName { get; set; }
        public bool IsRequired { get; set; }
    }

    public class ExpatDocumentGroupedByTemplateDTO
    {
        public string DesignationId { get; set; } // Group by DesignationId now
        public string DesignationName { get; set; } // Include DesignationName
        public bool IsRequired { get; set; } // This is based on the first DocumentTemplate
        public List<ExpatDocumentDTO> DocumentTemplates { get; set; }
    }

    public class ExpatDocumentDTO
    {
        public string Id { get; set; }
        public string DocumentName { get; set; }
        public bool IsRequired { get; set; }
    }

    public class ExpatDocumentGroupedByType
    {
        public string DesignationId { get; set; } // Group by DesignationId
        public string DesignationName { get; set; } // Include DesignationName
        public List<ExpatDocumentTemplate> DocumentTemplates { get; set; }
    }

    // DTO for Document Grouped by Designation
    public class ExpatDocumentGroupedByDesignationDTO
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public bool IsRequired { get; set; }
        public List<ExpatDocumentDTO> DocumentTemplates { get; set; }
    }

}
