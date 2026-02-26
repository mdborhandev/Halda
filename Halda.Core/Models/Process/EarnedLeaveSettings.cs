using Halda.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Process 
{ 
    public class EarnedLeaveSettings : BaseModel 
    { 
        public int ELDivisor { get; set; } 
        public bool CarryForwardUnusedEL { get; set; } 
        public bool MultiplierEnabled { get; set; } 
        public int? MultiplierFactor { get; set; }  
        public int? MultiplierServiceYears { get; set; } 
        public string PaymentPolicy { get; set; } 
        public decimal? CustomSplitPercentage { get; set; } 
        public bool ProcessingMode { get; set; } 
        public string AttendanceStatuses { get; set; } 
        public string DateRange { get; set; } 
        public SalaryType SalaryType { get; set; } // Added for Gross or Basic selection
                                               
    } 
}