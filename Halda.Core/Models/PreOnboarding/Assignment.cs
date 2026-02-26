using Halda.Core.Models.Variable;

namespace Halda.Core.Models
{
    public class Assignment : BaseModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Notice { get; set; }
        public DateOnly? DueDate { get; set; }
        public string? AssignBy { get; set; }
        public string? Files { get; set; }
        public string? JobPostId { get; set; }
        public JobPost? JobPost { get; set; }
        public bool IsFile { get; set; }
        public string? DesignationId { get; set; }
        public Designation? Designation { get; set; }

        // public string? ApplicantId { get; set; }
        // public virtual Applicant Applicant { get; set; }    
        //   public string? JobPostId { get; set; }
        //  public virtual JobPost JobPost { get; set; }       
        //  public virtual ICollection<ApplicantAssignment> ApplicantAssignments { get; set; } = new List<ApplicantAssignment>();
    }
}
