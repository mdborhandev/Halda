using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
   


   // [Table("DocType")]
    public class DocTypeModel : SelfModel
    {
        [Required]
        [StringLength(30)]
        [Display(Name = "Doc Type")]
        public string? DocType { get; set; }

        public int SLNo { get; set; }
        public string? DocFor { get; set; }
        public string? DocTypeValue { get; set; }

    }


    //[Table("DocPrefix")]
    public class DocPrefixModel : BaseModel
    {
        [Display(Name = "Doc Type")]
        //[Key, Column(Order = 0)]
        public string DocTypeId { get; set; }
        [ForeignKey("DocTypeId")]
        public virtual DocTypeModel? vDocTypes { get; set; }
        public bool IsManual { get; set; } = false;
        [Display(Name = "Doc Prefix")]

        public string? DocPrefix { get; set; }

        //[Display(Name = "No Length")]
        //public int Length { get; set; } = 0;

        //[Display(Name = "Visible For Entry")]
        //public bool isVisible { get; set; }

        public int LastDocNo { get; set; }
        public int FirstDocNo { get; set; }

        public bool YearSuffix { get; set; }
        public bool MonthSuffix { get; set; }
        public bool DateSuffix { get; set; }

        public string? LastGeneratedCode { get; set; }
        public string? Format { get; set; }


    }

    //[Table("ColumnFilter")]
    public class ColumnFilterModel : BaseModel
    {
        [StringLength(100)]
        public string? ListName { get; set; }

        public string? KeyValue { get; set; }

    }


}
