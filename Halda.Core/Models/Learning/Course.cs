using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class Course : BaseModel
    {



        public string Guid { get; set; }

        //public int L_id { get; set; }

        //public int Short_id { get; set; }

        public string Course_id { get; set; }

        public string Designation_id { get; set; }

        public string Title { get; set; } = "None";

        public string Main_description { get; set; } = "None";

        public int Completed { get; set; } = 0;

        public string Course_Type { get; set; } = "None";

        public decimal Fee { get; set; } = 0;
        public string currency { get; set; } = "$";

        public int Number_of_module { get; set; } = 0;

        public decimal Rating { get; set; } = 0;

        public int Number_of_review { get; set; } = 0;

        public int Number_of_assessment { get; set; } = 0;

        public float Duration { get; set; } = 0;
        public string Duration_unit { get; set; } = "None";

        public string About { get; set; } = "None";
        public string Assessment { get; set; } = "None";

        public string Course_outline { get; set; } = "None";

        public string Purpose { get; set; } = "None";

        public string Platform_type { get; set; } = "None";

        public string Resource { get; set; } = "None";
        public string Orgname { get; set; } = "None";

        public string Link { get; set; } = "None";

        public string Course_image { get; set; } = "None";
        public Boolean requested { get; set; }
        public string Certificate { get; set; }
    }
}
