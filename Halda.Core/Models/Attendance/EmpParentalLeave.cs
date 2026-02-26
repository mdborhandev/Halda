using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Attendance
{

    public partial class EmpParentalLeave : BaseModel
    {
        public string LeaveHistoryId { get; set; }
        [ForeignKey("LeaveHistoryId")]
        public virtual EmpLeaveAvail EmpLeaveAvail { get; set; }

        [Required]
        public string EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }

        [Required, Display(Name = "DesigName")]
        public string DesignationId { get; set; }
        [ForeignKey("DesignationId")]

        [Required]
        public virtual Designation Designation { get; set; }
        [Required]
        public string SectionId { get; set; }
        [ForeignKey("SectionId")]
        public virtual Section Section { get; set; }

        [Display(Name = "Date")]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Please fill up input date")]
        public DateTime InputDate { get; set; }

        [Display(Name = "From Date")]
        [DataType(DataType.Date), DisplayFormat(DataFormatString = "0:yyyy-MMM-dd")]
        [Required(ErrorMessage = "Please fill up from date")]
        public DateTime FromDate { get; set; }

        [Required, Display(Name = "To Date"),
         DataType(DataType.Date), DisplayFormat(DataFormatString = "0:yyyy-MMM-dd")]
        public DateTime? ToDate { get; set; }

        [Required]
        [Display(Name = "Total Day")]
        public double TotalDay { get; set; }

        [Display(Name = "Leave Type")]
        public string LeaveType { get; set; }

        [Required]
        [Display(Name = "Leave Application Count")]
        public double LeaveApplicationCount { get; set; }

        [Display(Name = "employee name")]
        public string EmpName { get; set; }


        [Display(Name = "Section Name")]
        public string SectionName { get; set; }


        [Display(Name = "Employee Code")]
        public string EmpCode { get; set; }

        [Required]
        [Display(Name = "GS")]
        public decimal GS { get; set; }
        [Required]
        [Display(Name = "BS")]
        public decimal BS { get; set; }

        [Display(Name = "FirstSalMonth")]
        public string? FirstSalMonth { get; set; }

        [Display(Name = "SecondSalMonth")]
        public string? SecondSalMonth { get; set; }

        [Display(Name = "ThirdSalMonth")]
        public string? ThirdSalMonth { get; set; }
        [Required]
        [Display(Name = "FirstAmt")]
        public decimal FirstAmt { get; set; }

        [Required]
        [Display(Name = "SecondAmt")]
        public decimal SecondAmt { get; set; }
        [Required]
        [Display(Name = "ThirdAmt")]
        public decimal ThirdAmt { get; set; }

        [Required]
        [Display(Name = "FirstDays")]
        public Single FirstDays { get; set; }

        [Required]
        [Display(Name = "SecondDays")]
        public Single SecondDays { get; set; }
        [Required]
        [Display(Name = "ThirdDays")]
        public Single ThirdDays { get; set; }

        [Required]
        [Display(Name = "TtlDays")]
        public Single TtlDays { get; set; }

        [Required]
        [Display(Name = "FirstPayment")]
        public decimal FirstPayment { get; set; }

        [Required]
        [Display(Name = "LastPayment")]
        public decimal LastPayment { get; set; }

        [Required]
        [Display(Name = "TtlAmount")]
        public decimal TtlAmount { get; set; }
        [Required]
        [Display(Name = "OtherBonus")]
        public decimal OtherBonus { get; set; }

        [Required]
        [Display(Name = "OtherDeduct")]
        public decimal OtherDeduct { get; set; }
        [Required]
        [Display(Name = "NetPayable")]
        public decimal NetPayable { get; set; }

        [Required]
        [Display(Name = "FirstPaid")]
        public bool FirstPaid { get; set; }
        [Required]
        [Display(Name = "LastPaid")]
        public bool LastPaid { get; set; }
        [Required]
        [Display(Name = "NoPay")]
        public bool NoPay { get; set; }

        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }
    }
}
