namespace GTR.Halda.Models.Dto
{

    public class DashboardModel
    {
        //public List<WeeklyAttendanceSummary>? Last7DaysData { get; set; }
        //public List<TeamMemberList>? TeamMembers { get; set; }
        //public List<Celebration>? Celebration { get; set; }
        //public List<Summary>? Summary { get; set; }
        public List<MonthlyAttendanceSummary>? MonthlyAttendanceSummary { get; set; }
        //public List<HolidayData>? ThisMonthHoliday { get; set; }
        //public List<LeaveTypeModel>? LeaveType { get; set; }
        public List<MenuModel>? MenuItem { get; set; }
        //public List<ShiftModel>? ShiftStartingAndEndingTime { get; set; }
        //public List<MemberModel>? PersonalProfile { get; set; }
        //public bool? IsCompanySetupDone { get; set; }
    }

    public class WeeklyAttendanceSummary
    {
        public string? Date { get; set; }
        public List<CheckList>? CheckList { get; set; }
    }
    public class WeeklyAttendanceSummaryDTO
    {
        public DateTime Date { get; set; }
        public bool? IsCheckIn { get; set; }
        public string? TimeIn { get; set; }
        public bool? IsAppCheckIn { get; set; }
    }

    public class CheckList
    {
        public bool? IsCheckIn { get; set; }
        public string? TimeIn { get; set; }
        public bool? IsAppCheckIn { get; set; }
    }

    public class TeamMemberList
    {
        public MemberModel? Member { get; set; }
        public DateStatusModel? StatusData { get; set; }
    }
    public class MemberModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public byte[]? Image64 { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? IsFollowing { get; set; }
    }

    public class MMemberModel
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhotoPath { get; set; }
        public byte[]? Image64 { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        //public string? Email { get; set; }
        //public string? Phone { get; set; }
        //public bool? IsFollowing { get; set; }
    }

    public class DateStatusModel
    {
        public string? StatusFlag => GetStatusFlag();
        public string? StatusMessage => GetStatusMessage();
        public string? Statustext { get; set; }
        string GetStatusFlag()
        {
            if (Statustext == "P")
            {
                return "Present";
            }
            else if (Statustext == "A" || Statustext == "Ab")
            {
                return "Absent";
            }
            else if (Statustext == "L")
            {
                return "Late";
            }
            else if (Statustext == "W")
            {
                return "Weekend";
            }
            else if (Statustext == "WH")
            {
                return "Weekend & Holiday";
            }
            else if (Statustext == "H")
            {
                return "Holiday";
            }
            else if (Statustext == "GH")
            {
                return "GovtHoliday";
            }
            else if (Statustext == "EL")
            {
                return "EarlyLeave";
            }
            else if (Statustext == "CL")
            {
                return "CasualLeave";
            }
            else if (Statustext == "SL")
            {
                return "SickLeave";
            }
            else if (Statustext == "ML")
            {
                return "MaternityLeave";
            }
            return "NotFound";
        }

        string GetStatusMessage()
        {
            if (Statustext == "P")
            {
                return "Present";
            }
            else if (Statustext == "A" || Statustext == "Ab")
            {
                return "Absent";
            }
            else if (Statustext == "L")
            {
                return "Late";
            }
            else if (Statustext == "W")
            {
                return "Weekend";
            }
            else if (Statustext == "WH")
            {
                return "Weekend & Holiday";
            }
            else if (Statustext == "H")
            {
                return "Holiday";
            }
            else if (Statustext == "GH")
            {
                return "Govt. Holiday";
            }
            else if (Statustext == "EL")
            {
                return "Early Leave";
            }
            else if (Statustext == "CL")
            {
                return "Casual Leave";
            }
            else if (Statustext == "SL")
            {
                return "Sick Leave";
            }
            else if (Statustext == "ML")
            {
                return "Maternity Leave";
            }
            return "Not Found";
        }
    }

    public class MemberListDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public byte[]? Image64 { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool? IsFollowing { get; set; }
        public string? StatusFlag { get; set; }
        public string? StatusMessage { get; set; }
        //For celebrationList
        public string? celebrationname { get; set; }

    }

    public class Celebration
    {
        public string? CelebrationName { get; set; }
        public List<MemberModel>? CelebrationPerson { get; set; }
    }

    public class Summary
    {
        public string? Text { get; set; }
        public int? Value { get; set; }
        public int? TotalCount { get; set; }
    }
    public class SummaryDTO
    {
        public int TtlWorkinDays { get; set; }
        public int TtlPresent { get; set; }
        public int TtlAbsent { get; set; }
        public int TtlLate { get; set; }
        public int TtlCL { get; set; }
        public int TtlSL { get; set; }
        public int TtlEL { get; set; }
        public int TtlML { get; set; }
        public int TtlHDay { get; set; }
        public int TtlWDay { get; set; }
    }


    public class MonthlyAttendanceSummary
    {
        public string? Month { get; set; }
        public List<StatusData>? Data { get; set; }
    }

    public class StatusData
    {
        public DateStatusModel? Status { get; set; }
        public List<string> Date { get; set; }
    }

    public class HolidayData
    {
        public DateStatusModel? Status { get; set; }
        public List<string>? Date { get; set; }
    }

    public class LeaveTypeModel
    {
        public int? TotalCount { get; set; }
        public int Used { get; set; }
        public string? LeaveHeader { get; set; }
        public string? LeaveTypeId { get; set; }
    }

    public class MenuModel
    {
        //"text": "String it will be displayed", "Expense List"
        //"value": "String" "uniqueid"
        public string? Text { get; set; }
        public string? Value { get; set; }

    }

    public class ShiftModel
    {
        public string? ShiftName { get; set; }
        public string? ShiftId { get; set; }
        public string? StartingTime { get; set; }
        public string? EndingTime { get; set; }
    }


}
