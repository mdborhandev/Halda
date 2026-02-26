namespace Halda.Core.Models.Offboarding
{
    public class HandoverItems : BaseModel
    {
        public string? HandoverCategoryId { get; set; }
        public HandoverCategory? HandoverCategory { get; set; }
        public string? HandoverStagesId { get; set; }
        public HandoverStage? HandoecrStages { get; set; }
        public string? DocType { get; set; }
        public string? DocPath { get; set; }
    }
}
