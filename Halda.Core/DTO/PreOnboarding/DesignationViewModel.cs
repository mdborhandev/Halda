namespace Halda.Core.DTO
{
    public class DesignationViewModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? CreateDate { get; set; }
        public string? ActivationDate { get; set; }
        public string? Attachment { get; set; }
        public string? EffectiveDate { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public List<MilestoneViewModel>? MilestoneViewModels { get; set; }
        public List<JobListDTO>? JobLists { get; set; }
    }
}
