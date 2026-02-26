using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class SubSection : BaseModel
    {
        public string SubSectionName { get; set; } = string.Empty;
        public string? LocalName { get; set; } = string.Empty;
        public int? SLNo { get; set; } // Serial number for the sub-section
        public string? DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
        public string? SectionId { get; set; }
        [ForeignKey("SectionId")]
        public Section? Section { get; set; }
    }
}
