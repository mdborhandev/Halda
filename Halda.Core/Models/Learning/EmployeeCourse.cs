using Halda.Core.Models.Onboarding;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class EmployeeCourse : BaseModel
    {
  

        public string Guid { get; set; }

        public int L_id { get; set; }

        public int Short_id { get; set; }

        public string Employee_id { get; set; }

        public string Course_id { get; set; }

        public decimal Progress { get; set; }

        public string Certificate_file { get; set; } = "None";

        public float Final_assessment_result { get; set; }

        public decimal Rating { get; set; }

        public string Review { get; set; }

        public string Profile_link { get; set; } = "None";

        public DateTime Completion_Date { get; set; }

        public string Request_status { get; set; } = "None";
        public string Remark { get; set; } = "None";

        public string Status { get; set; }

        public string qrPath { get; set; }


    }
}
