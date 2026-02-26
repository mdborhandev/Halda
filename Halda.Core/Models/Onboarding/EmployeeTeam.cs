using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Onboarding
{
    public class EmployeeTeam : BaseModel
    {
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
        public string MemberId { get; set; }
        [ForeignKey("MemberId")]
        public Employee? Member { get; set; }
        public DateTime? JoinedDate { get; set; }
        public bool? IsTeamHead { get; set; }

    }


    public class TeamMemberDTO
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmployeeCode { get; set; }
        public string EmpPhotoPath { get; set; }
        public string DesignationName { get; set; }
        public string DepartmentName { get; set; }
        public string PrimaryEmail { get; set; }
        public string EmployeeType { get; set; }
    }


}
