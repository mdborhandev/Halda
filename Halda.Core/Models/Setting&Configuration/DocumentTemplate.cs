namespace Halda.Core.Models.Variable
{
    public class DocumentTemplate : BaseModel
    {
        public Designation? Designation { get; set; }
        public string? DesignationId { get; set; }
        public string? DocumentName { get; set; }
        public bool IsRequired { get; set; }
    }


    public class DocumentGroupedByTemplateDTO
    {
        public string DesignationId { get; set; } // Group by DesignationId now
        public string DesignationName { get; set; } // Include DesignationName
        public bool IsRequired { get; set; } // This is based on the first DocumentTemplate
        public List<DocumentDTO> DocumentTemplates { get; set; }
    }

    public class DocumentDTO
    {
        public string Id { get; set; }
        public string DocumentName { get; set; }
        public bool IsRequired { get; set; }
    }

    public class DocumentGroupedByType
    {
        public string DesignationId { get; set; } // Group by DesignationId
        public string DesignationName { get; set; } // Include DesignationName
        public List<DocumentTemplate> DocumentTemplates { get; set; }
    }

    // DTO for Document Grouped by Designation
    public class DocumentGroupedByDesignationDTO
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public bool IsRequired { get; set; }
        public List<DocumentDTO> DocumentTemplates { get; set; }
    }
}
