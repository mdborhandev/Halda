namespace Halda.Core.Models.Offboarding
{
    public class UserHandoverItems : BaseModel
    {
        public string? HandoverCategoryId { get; set; }
        public UserHandoverCategory? HandoverCategory { get; set; }
        public string? HandoverStagesId { get; set; }
        public UserHandoverStage? HandoverStage { get; set; }
        public string? DocType { get; set; }
        public string? DocPath { get; set; }
    }
}
