namespace Halda.Core.DTO.DashBoard
{
    public class DashBoardDto
    {
        public int TotalApplicant { get; set; }
        public int Shortlisted { get; set; }
        public int Hiredcandidiate { get; set; }
        public int RejectCandidiate { get; set; }
        public int ApplicantDecline { get; set; }
        public int Interview { get; set; }
    }

    public class EmployeeShiftAttendanceSummaryDTO
    {
        public int TotalDays { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Weekends { get; set; }
        public int Holidays { get; set; }
        public double TotalWorkedTime { get; set; }
        public double TotalOvertime { get; set; }
        public double TotalLateDuration { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; }
        public double AttendancePercentage { get; set; }
        public int OvertimeDays { get; set; }
        public int MissedShift { get; set; }
        public int DaysOut { get; set; }
        public int IncompleteRecords { get; set; }

    }

    public class EmployeeShiftAttendanceStatsDTO
    {
        public int missed_count { get; set; }
        public int early_out_count { get; set; }
        public int incomplete_count { get; set; }

    }
}
