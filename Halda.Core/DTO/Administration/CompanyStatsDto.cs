namespace Halda.Core.DTO.Administration
{
    public class CompanyStatsDto
    {
        public int DepartmentCount { get; set; }
        public int DesignationCount { get; set; }
        public int GradeCount { get; set; }
        public int UnitCount { get; set; }
        public int LineCount { get; set; }
        public int FloorCount { get; set; }
        public int SectionCount { get; set; }
        public int SubSectionCount { get; set; }
        public int BankCount { get; set; }
        public int BankBranchCount { get; set; }
        public int StampCount { get; set; }
        public int BusStopCount { get; set; }
        public int ProcessLockCount { get; set; }
        public int DistrictCount { get; set; }
        public int PostOfficeCount { get; set; }
        public int PoliceStationCount { get; set; }
        public int ChecklistCount { get; set; }
        public int ResourceCount { get; set; }
        public int AllowanceCount { get; set; }
        public int DocumentCount { get; set; }
        public int VerificationCount { get; set; }
        public int CommonDataCount { get; set; }
        public int EmailCount { get; set; }
        public int DocumentPrefixCount { get; set; }
        public int FiscalCount { get; set; }
        public int SalarySetupCount { get; set; }
        public int ApprovallevelCount { get; set; }
        public int ApprovalDataCount { get; set; }
        public int OffboardignChecklist { get; set; }
    }

    public class CompanyDetailsDto
    {
        public string CompanyId { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public string CurrencySymbol { get; set; }
    }
}