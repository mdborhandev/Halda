namespace Halda.Core.Models.Variable
{
    public class Grade : BaseModel
    {
        public string GradeName { get; set; } = string.Empty;
        public string? LocalName { get; set; } = string.Empty;
        public int? MinimumGS { get; set; } // Minimum grade scale
        public int? TotalManpower { get; set; } // Total manpower count
        public string? SalaryRange { get; set; } = string.Empty;
        public int? Order { get; set; } = 0;
    }
}
