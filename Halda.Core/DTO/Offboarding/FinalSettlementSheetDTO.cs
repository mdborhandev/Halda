namespace Halda.Core.DTO.Offboarding
{
    public class FinalSettlementSheetDTO
    {
        public string id { get; set; }
        public string employeeId { get; set; }
        public string employeeCode { get; set; }
        public string employeeName { get; set; }
        public DateTime? joiningDate { get; set; }
        public string departmentName { get; set; }
        public string designationName { get; set; }
        public string lineName { get; set; }
        public string floorName { get; set; }
        public string sectionName { get; set; }
        public string subSectionName { get; set; }
        public string companyName { get; set; }
        public string companyAddress { get; set; }
        public string gender { get; set; }
        public string primaryEmail { get; set; }
        public string primaryMobile { get; set; }
        public DateTime releaseDate { get; set; }
        public Dictionary<string, string> componentMappings { get; set; }
        public Dictionary<string, string> componentLabels { get; set; }

        // CHANGED: Use nullable double to match database structure
        public Dictionary<string, double?> componentDays { get; set; }

        // Addition fields
        public double? add1 { get; set; }
        public double? add2 { get; set; }
        public double? add3 { get; set; }
        public double? add4 { get; set; }
        public double? add5 { get; set; }
        public double? add6 { get; set; }
        public double? add7 { get; set; }
        public double? add8 { get; set; }
        public double? add9 { get; set; }
        public double? add10 { get; set; }
        public double? add11 { get; set; }
        public double? add12 { get; set; }
        public double? add13 { get; set; }
        public double? add14 { get; set; }
        public double? add15 { get; set; }
        public double? add16 { get; set; }
        public double? add17 { get; set; }
        public double? add18 { get; set; }
        public double? add19 { get; set; }
        public double? add20 { get; set; }
        public double? add21 { get; set; }
        public double? add22 { get; set; }
        public double? add23 { get; set; }
        public double? add24 { get; set; }
        public double? add25 { get; set; }

        // Deduction fields
        public double? ded1 { get; set; }
        public double? ded2 { get; set; }
        public double? ded3 { get; set; }
        public double? ded4 { get; set; }
        public double? ded5 { get; set; }
        public double? ded6 { get; set; }
        public double? ded7 { get; set; }
        public double? ded8 { get; set; }
        public double? ded9 { get; set; }
        public double? ded10 { get; set; }
        public double? ded11 { get; set; }
        public double? ded12 { get; set; }
        public double? ded13 { get; set; }
        public double? ded14 { get; set; }
        public double? ded15 { get; set; }
        public double? ded16 { get; set; }
        public double? ded17 { get; set; }
        public double? ded18 { get; set; }
        public double? ded19 { get; set; }
        public double? ded20 { get; set; }
        public double? ded21 { get; set; }
        public double? ded22 { get; set; }
        public double? ded23 { get; set; }
        public double? ded24 { get; set; }
        public double? ded25 { get; set; }

        // Allowance Addition fields
        public double? AllowAdd1 { get; set; }
        public double? AllowAdd2 { get; set; }
        public double? AllowAdd3 { get; set; }
        public double? AllowAdd4 { get; set; }
        public double? AllowAdd5 { get; set; }
        public double? AllowAdd6 { get; set; }
        public double? AllowAdd7 { get; set; }
        public double? AllowAdd8 { get; set; }
        public double? AllowAdd9 { get; set; }
        public double? AllowAdd10 { get; set; }

        // Allowance Deduction fields
        public double? AllowDed1 { get; set; }
        public double? AllowDed2 { get; set; }
        public double? AllowDed3 { get; set; }
        public double? AllowDed4 { get; set; }
        public double? AllowDed5 { get; set; }
        public double? AllowDed6 { get; set; }
        public double? AllowDed7 { get; set; }
        public double? AllowDed8 { get; set; }
        public double? AllowDed9 { get; set; }
        public double? AllowDed10 { get; set; }

        public string attnAllowDetails { get; set; }
        public double? totalAddition { get; set; }
        public double? totalDeduction { get; set; }
        public double? netAmount { get; set; }
        public string year { get; set; }
        public string month { get; set; }
        public DateTime? dateAdded { get; set; }
        public Dictionary<string, double>? installment { get; set; }
        public bool isPaid { get; set; }
        public bool isEdited { get; set; }
    }

    public class YearMonthDTO
    {
        public string Year { get; set; }
        public string Month { get; set; }
    }
}