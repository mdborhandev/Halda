using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Learning
{
    public class CourseModule : BaseModel
    {
  

        public string Guid { get; set; }

        public int L_id { get; set; }

        public int Short_id { get; set; }

        public string Course_id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int Serial { get; set; }

        public int Duration { get; set; }

        public int Number_of_video { get; set; }

        public int Number_of_Reading { get; set; }

        public int Number_of_Quizze { get; set; }

        public int Number_of_Assignment { get; set; }
    }
}
