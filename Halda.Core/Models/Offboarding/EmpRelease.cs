using Halda.Core.Models.Onboarding;

namespace Halda.Core.Models.Offboarding
{
    public class EmpRelease : BaseModel
    {
        public string? EmpId { get; set; }
        public Employee? Emp { get; set; } 
        public DateTime ReleaseDate { get; set; }
        public string? ReleaseType { get; set; }
        public DateTime LastPresentDate { get; set; }
        public DateTime SubmitDate { get; set; }
        public string? Remarks { get; set; }
        public string? ResignLetter { get; set; }
        public string? SupportingDocuments { get; set; }
        public string? ServiceLength { get; set; }
        public string? NoticeDayServed { get; set; }

    }
}
