using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Learning
{
    public class Assessment : BaseModel
    {
       

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int L_id { get; set; }

        public string Guid { get; set; }

        public int Short_id { get; set; }

        public string Course_id { get; set; }

        public string Material_id { get; set; }

        public string Module_id { get; set; }

        public string Question_type { get; set; }

        public string Question { get; set; }

        public string Option_1 { get; set; }

        public string Option_2 { get; set; }

        public string Option_3 { get; set; }

        public string Option_4 { get; set; }

        public string Correct_ans { get; set; }

        public string Question_image { get; set; }

        public string Answer_image_1 { get; set; }

        public string Answer_image_2 { get; set; }

        public string Answer_image_3 { get; set; }

        public string Answer_image_4 { get; set; }

        public int point { get; set; }

        public int Pass_Mark { get; set; }
        public int time { get; set; }
      

        public int Question_serial { get; set; }
    }

}
