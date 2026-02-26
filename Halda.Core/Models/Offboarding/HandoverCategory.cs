namespace Halda.Core.Models.Offboarding
{
    public class HandoverCategory : BaseModel
    {
        public string? CategoryType { get; set; }// e.g., Face, LinkedIn
        public string? HandoverStageId { get; set; }// Foreign key for stage
        public HandoverStage? HandoverStage { get; set; } // Reference to stage
        public virtual ICollection<HandoverItems>? Items { get; set; } = new List<HandoverItems>();
    }
}
