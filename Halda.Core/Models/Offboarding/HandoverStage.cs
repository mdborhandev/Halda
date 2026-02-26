namespace Halda.Core.Models.Offboarding
{
    public class HandoverStage : BaseModel
    {
        public string? StageType { get; set; }  // e.g., NID, SocialMedia

        public string? HandoverDepartmentsId { get; set; }
        public HandoverDepartments? HandoverDepartments { get; set; }

        // Allow stages to directly contain items
        public virtual ICollection<HandoverItems>? Items { get; set; } // Optional items

        // Allow stages to contain categories
        public virtual ICollection<HandoverCategory>? Categories { get; set; } // Optional categories
    }
}
