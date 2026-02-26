namespace Halda.Core.Models.Offboarding
{
    public class UserHandoverCategory : BaseModel
    {
        public string? CategoryType { get; set; }// e.g., Face, LinkedIn
        public string? CategoryPath { get; set; }
        public string? HandoverStageId { get; set; }// Foreign key for stage
        public UserHandoverStage? HandoverStage { get; set; } // Reference to stage
        public virtual ICollection<UserHandoverItems>? Items { get; set; } = new List<UserHandoverItems>();
    }
}
