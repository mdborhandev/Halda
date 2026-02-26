namespace Halda.Core.Models.Offboarding
{
    public class UserHandoverStage : BaseModel
    {
        public string? StageType { get; set; }  // e.g., NID, SocialMedia
        public string? HandoverDepartmentsId { get; set; }
        public UserHandoverDepartments? HandoverDepartments { get; set; }
        public virtual ICollection<UserHandoverItems>? Items { get; set; } // Optional items
        public virtual ICollection<UserHandoverCategory>? Categories { get; set; } // Optional categories
    }
}
