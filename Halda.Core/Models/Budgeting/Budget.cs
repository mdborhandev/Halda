using Halda.Core.Models.Variable;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Budgeting
{
    public class Budget : BaseModel
    {
        [Required]
        [ForeignKey("Department")]
        public string DeptId { get; set; }

        [Required]
        [ForeignKey("Designation")]
        public string DesgId { get; set; }
        public string FiscalYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Duration { get; set; }
        public int CurrentManPower { get; set; }
        public int ManPowerRequested { get; set; }
        public double EstimatedCost { get; set; }
        public double? RealCost { get; set; }
        [Required]
        [ForeignKey("Requisition")]
        public string RequisitionId { get; set; }
        public virtual Department Department { get; set; }
        public virtual Designation Designation { get; set; }

    }


}
