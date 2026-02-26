namespace Halda.Core.Models.Administration
{
    public class DocPrefixDTO
    {
        public bool isManual { get; set; } = false;
        public string? DocPrefix { get; set; }
        public int LastDocNo { get; set; }
        public int FirstDocNo { get; set; }
        public bool YearSuffix { get; set; }
        public bool MonthSuffix { get; set; }
        public bool DateSuffix { get; set; }
        public string? LastGeneratedCode { get; set; }
        public string? Format { get; set; }
    }
}