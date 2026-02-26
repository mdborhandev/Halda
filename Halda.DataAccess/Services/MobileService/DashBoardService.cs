using GTR.Halda.Models.Dto;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Services.MobileService
{
    public class DashBoardService : IDashBoardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor context;
        private readonly HaldaDbContext _dbContext;

        public DashBoardService(IUnitOfWork unitOfWork, IHttpContextAccessor context, HaldaDbContext dbContext)
        {
            _unitOfWork = unitOfWork;
            this.context = context;
            _dbContext = dbContext;
        }
        public DashboardModel GetDashboardData(string comid, string userid)
        {
            DashboardModel dashboard = new DashboardModel();

            // Fetch data and populate the DashboardModel
            //dashboard.Last7DaysData = GetLast7DaysData(comid, userid).GetAwaiter().GetResult();
            //dashboard.TeamMembers = GetTeamMembers(comid, userid).GetAwaiter().GetResult();
            //dashboard.Celebration = GetCelebrationData(comid).GetAwaiter().GetResult();
            //dashboard.Summary = GetSummaryData(comid, userid).GetAwaiter().GetResult();
            dashboard.MonthlyAttendanceSummary = Get12MonthAttendanceSummary(comid, userid).GetAwaiter().GetResult();
            //dashboard.ThisMonthHoliday = GetThisMonthHolidayData(comid).GetAwaiter().GetResult();
            //dashboard.LeaveType = GetLeaveTypeData(comid, userid).GetAwaiter().GetResult();
            dashboard.MenuItem = GetMenuItemData().GetAwaiter().GetResult();
            //dashboard.ShiftStartingAndEndingTime = GetShiftModelData(comid).GetAwaiter().GetResult();
            //dashboard.PersonalProfile = GetPersonalProfileData(comid, userid).GetAwaiter().GetResult();
            //dashboard.IsCompanySetupDone = IsCompanySetupDone(comid).GetAwaiter().GetResult();

            return dashboard;
        }




        //public async Task<List<WeeklyAttendanceSummary>> GetLast7DaysData(string comid, string EmpId)
        //{
        //    DateTime dtFrom = DateTime.UtcNow.AddDays(-7);
        //    DateTime dtTo = DateTime.UtcNow;

        //    #region OldApproach Commented 
        //var query = $"SELECT * from fun_attendance_summary_app('{comid}','{EmpId}','{dtFrom}','{dtTo}')";

        //var AttendanceList = Helper.ExecFunMapListT<WeeklyAttendanceSummaryDTO>(query);


        //List <WeeklyAttendanceSummary> WeeklyAttendanceList = new List<WeeklyAttendanceSummary>();


        //List<CheckList> CheckList = new List<CheckList>();

        //foreach (var item in AttendanceList)
        //{
        //    CheckList CheckListObj = new CheckList
        //    {
        //        IsCheckIn = item.IsCheckIn,
        //        TimeIn = item.TimeIn,
        //        IsAppCheckIn = item.IsAppCheckIn
        //    };
        //    CheckList.Add(CheckListObj);
        //}

        //if (AttendanceList is not null)
        //{
        //    foreach (var item in AttendanceList)
        //    {
        //        WeeklyAttendanceSummary attendence = new WeeklyAttendanceSummary
        //        {
        //            Date = item.Date,
        //            CheckList = CheckList
        //        };
        //        WeeklyAttendanceList.Add(attendence);
        //    }

        //}
        //    #endregion OldApproach Commented

        //    var AttendanceList = await _unitOfWork.HR_RawData_AppRepo.Queryable();
        //    AttendanceList = AttendanceList.Where(r => r.ComId == comid && r.EmpId == EmpId
        //                                                                            && r.dtPunchDate >= dtFrom && r.dtPunchDate <= dtTo);
        //    var last7DaysData = AttendanceList
        //        .OrderBy(data => data.dtPunchDate)
        //        .GroupBy(order => order.dtPunchDate.Date)
        //        .Select(group => new WeeklyAttendanceSummary
        //        {
        //            Date = group.Key.ToUniversalTime().UtcString(),
        //            CheckList = group.Select(order => new CheckList
        //            {
        //                IsCheckIn = (group.OrderByDescending(c => c.dtPunchTime).FirstOrDefault().dtPunchTime == order.dtPunchTime) ? false : order.IsCheckIn,
        //                TimeIn = order.dtPunchTime.ToUniversalTime().UtcString(),
        //                IsAppCheckIn = order.IsAppCheckIn
        //            }).ToList()
        //        })
        //        .ToList();

        //    return last7DaysData;
        //}

        //public async Task<List<TeamMemberList>> GetTeamMembers(string comid, string userid)
        //{
        //    var query = $"SELECT * from fun_get_team_members('{comid}','{userid}')";

        //    var TeammeamberList = Helper.ExecFunMapListT<MemberListDTO>(query);

        //    var teamMemberList = TeammeamberList.Select(data => new TeamMemberList
        //    {
        //        Member = new MemberModel
        //        {
        //            Id = data.Id,
        //            Name = data.Name,
        //            ImageUrl = data.ImageUrl,
        //            Designation = data.Designation,
        //            Department = data.Department,
        //            Email = data.Email,
        //            Phone = data.Phone,
        //            IsFollowing = data.IsFollowing


        //        },
        //        StatusData = new DateStatusModel
        //        {
        //            Statustext = data.StatusFlag,

        //        },
        //    }).ToList();

        //    await Task.CompletedTask;
        //    return teamMemberList;
        //}

        //public async Task<List<Celebration>> GetCelebrationData(string comid)
        //{
        //    var query = $"SELECT * from get_celebrations_today('{comid}')";

        //    var celebrationListFromDb = Helper.ExecFunMapListT<MemberListDTO>(query);

        //    var celebrationList = new List<Celebration>();
        //    var birthday = new Celebration();
        //    var anniversary = new Celebration();
        //    var birthdayList = new List<MemberModel>();
        //    var anniversaryList = new List<MemberModel>();

        //    foreach (var item in celebrationListFromDb)
        //    {
        //        if (item.celebrationname == "Birthday")
        //        {
        //            var listToAdd = new MemberModel
        //            {
        //                Id = item.Id,
        //                Name = item.Name,
        //                ImageUrl = item.ImageUrl,
        //                Designation = item.Designation,
        //                Department = item.Department,
        //                Email = item.Email,
        //                Phone = item.Phone,
        //                IsFollowing = item.IsFollowing

        //            };
        //            birthdayList.Add(listToAdd);
        //            //Add Birthday List
        //            birthday.CelebrationName = "Birthday";
        //            birthday.CelebrationPerson = birthdayList;
        //            celebrationList.Add(birthday);
        //        }
        //        else if (item.celebrationname == "Anniversary")
        //        {
        //            var listToAdd = new MemberModel
        //            {
        //                Id = item.Id,
        //                Name = item.Name,
        //                ImageUrl = item.ImageUrl,
        //                Designation = item.Designation,
        //                Department = item.Department,
        //                Email = item.Email,
        //                Phone = item.Phone,
        //                IsFollowing = item.IsFollowing

        //            };
        //            anniversaryList.Add(listToAdd);
        //            //Add Aniversary List
        //            anniversary.CelebrationName = "Anniversary";
        //            anniversary.CelebrationPerson = anniversaryList;
        //            celebrationList.Add(anniversary);
        //        }
        //    }

        //    await Task.CompletedTask;
        //    return celebrationList;
        //}
        //public async Task<List<LeaveTypeModel>> GetLeaveTypeData(string comid, string empid)
        //{
        //    var employeeLeaveBalance = await _unitOfWork.HR_Leave_BalanceRepo.Single(l => l.ComId == comid && l.EmpId == empid);
        //    if (employeeLeaveBalance is not null)
        //    {
        //        var leaveTypeList = new List<LeaveTypeModel>
        //        {
        //            new LeaveTypeModel
        //            {
        //                TotalCount = (int)employeeLeaveBalance.CL,
        //                Used = (int)employeeLeaveBalance.ACL,
        //                LeaveHeader = "CasualLeave",
        //                LeaveTypeId = "casualleave"
        //            },
        //            new LeaveTypeModel
        //            {
        //                TotalCount = (int)employeeLeaveBalance.SL,
        //                Used = (int)employeeLeaveBalance.ASL,
        //                LeaveHeader = "SickLeave",
        //                LeaveTypeId = "sickleave"
        //            },
        //            new LeaveTypeModel
        //            {
        //                TotalCount = (int)employeeLeaveBalance.EL,
        //                Used = (int)employeeLeaveBalance.AEL,
        //                LeaveHeader = "EarnLeave ",
        //                LeaveTypeId = "earnleave"
        //            }
        //        };
        //        return leaveTypeList;
        //    }

        //    return new List<LeaveTypeModel>();
        //}

        public async Task<List<MenuModel>> GetMenuItemData()
        {
            //var MenuList = new List<MenuModel>();
            var MenuList = new List<MenuModel>
            {
                new MenuModel
                {
                    Text = "Attendance",
                    Value = "attendance"
                },

                //new MenuModel
                //{
                //    Text = "Payslip",
                //    Value = "payslip"
                //},
                //new MenuModel
                //{
                //    Text = "Expense",
                //    Value = "expense"
                //},

                new MenuModel
                {
                    Text = "Documents",
                    Value = "documents"
                },
                //new MenuModel
                //{
                //    Text = "Company",
                //    Value = "company"
                //},
                new MenuModel
                {
                    Text = "Leave Balance",
                    Value = "leaveBalance"
                },
                new MenuModel
                {
                    Text = "Fixed Attendance",
                    Value = "fixedAttendance"
                },
                new MenuModel
                {
                    Text = "Approvals",
                    Value = "approvals"
                },
                //new MenuModel
                //{
                //    Text = "Payslip",
                //    Value = "payslip"
                //},
            };
            //bool isAdmin = context.HttpContext.User.IsInRole("CompanyOwer") || context.HttpContext.User.IsInRole("CompanyAdmin") || context.HttpContext.User.IsInRole("SuperAdmin");

            if (context.HttpContext.User.IsInRole("CompanyOwer") || context.HttpContext.User.IsInRole("CompanyAdmin") || context.HttpContext.User.IsInRole("SuperAdmin"))
            {
                var adminList = new List<MenuModel>
            {
                //  new MenuModel
                //{
                //    Text = "Payslip List",
                //    Value = "payslipList"
                //},
                //new MenuModel
                //{
                //    Text = "Job Cards",
                //    Value = "jobCardList"
                //},
                new MenuModel
                {
                    Text = "Attendance Summary",
                    Value = "attendanceSummary"
                },
                //new MenuModel
                //{
                //    Text = "Payroll",
                //    Value = "payroll"
                //},
                new MenuModel
                {
                    Text = "Approvals List",
                    Value = "approvalsList"
                },
                //new MenuModel
                //{
                //    Text = "ExpenseList",
                //    Value = "expenseList"
                //},
                //new MenuModel
                //{
                //    Text = "Leave Summary",
                //    Value = "leaveSummary"
                //},
                new MenuModel
                {
                    Text = "All Leave Balance",
                    Value = "allLeaveBalance"
                },
                new MenuModel
                {
                    Text = "Manage Leave",
                    Value = "manageLeave"
                },
                new MenuModel
                {
                    Text = "All Fixed Attendance",
                    Value = "allFixedAttendance"
                },
                };
                MenuList.AddRange(adminList);
            }

            await Task.CompletedTask;
            return MenuList.OrderBy(x => x.Text).ToList();
        }

        //public async Task<List<MonthlyAttendanceSummary>> Get12MonthAttendanceSummary(string comid, string empid)
        //{
        //    try
        //    {
        //        var today = DateTime.Now;
        //        var firstDayOfLast12Months = new DateTime(today.Year, today.Month, 1).AddMonths(-12).ToUniversalTime();

        //        var last12MonthsData = await _dbContext.attendanceprocesseddata
        //              .Where(entry => entry.PunchDate >= firstDayOfLast12Months
        //                           && entry.CompanyId == comid && entry.EmployeeId == empid);

        //        var result = last12MonthsData
        //                    .OrderBy(data => data.DtPunchDate)
        //                    .GroupBy(order => order.DtPunchDate.Value.ToString("yyyy-MM"))
        //                    .Select(group => new MonthlyAttendanceSummary
        //                    {
        //                        Month = group.Key + "-01T00:00:00.000Z",
        //                        Data = group
        //                            .GroupBy(statusData => statusData.Status)  // Group by status within the month
        //                            .Select(statusGroup => new StatusData
        //                            {
        //                                Status = new DateStatusModel
        //                                {
        //                                    Statustext = statusGroup.Key,

        //                                },
        //                                Date = statusGroup
        //                                    .Select(order => DateTimeHelper.ConvertUtcToLocal(order.DtPunchDate ?? DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss.fffZ"))
        //                                    .ToList()
        //                            })
        //                            .ToList()
        //                    })
        //                    .ToList();


        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<MonthlyAttendanceSummary>();
        //    }

        //public async Task<List<MonthlyAttendanceSummary>> Get12MonthAttendanceSummary(string comid, string empid)
        //{
        //    try
        //    {
        //        var today = DateTime.Now;
        //        var firstDayOfLast12Months = new DateTime(today.Year, today.Month, 1).AddMonths(-12).ToUniversalTime();
        //        var last12MonthsData = await _dbContext.attendanceprocesseddata
        //        .Where(entry => entry.PunchDate >= firstDayOfLast12Months
        //                     && entry.CompanyId == comid && entry.EmployeeId == empid)
        //        .Select(entry => new
        //        {
        //            entry.PunchDate,
        //            entry.Status,
        //            CardNo = entry.CardNo ?? string.Empty // Handle null values for cardno
        //        })
        //        .ToListAsync();

        //        var result = last12MonthsData
        //                    .OrderBy(data => data.PunchDate)
        //                    .GroupBy(order => order.PunchDate.Value.ToString("yyyy-MM"))
        //                    .Select(group => new MonthlyAttendanceSummary
        //                    {
        //                        Month = group.Key + "-01T00:00:00.000Z",
        //                        Data = group
        //                            .GroupBy(statusData => statusData.Status)  // Group by status within the month
        //                            .Select(statusGroup => new StatusData
        //                            {
        //                                Status = new DateStatusModel
        //                                {
        //                                    Statustext = statusGroup.Key,
        //                                },
        //                                Date = statusGroup
        //                                    .Select(order => DateTimeHelper.ConvertUtcToLocal(order.PunchDate ?? DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss.fffZ"))
        //                                    .ToList()
        //                            })
        //                            .ToList()
        //                    })
        //                    .ToList();

        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<MonthlyAttendanceSummary>();
        //    }
        //}



        public async Task<List<MonthlyAttendanceSummary>> Get12MonthAttendanceSummary(string comid, string empid)
        {
            try
            {
                var today = DateTime.Now;
                var currentMonthStart = new DateTime(today.Year, today.Month, 1);

                var attendanceStartDate = currentMonthStart.AddMonths(-12);
                var attendanceEndDate = currentMonthStart.AddMonths(1).AddDays(-1);

                var holidayStartDate = currentMonthStart.AddMonths(-6);
                var holidayEndDate = currentMonthStart.AddMonths(6).AddDays(-1);

                var last12MonthsData = await _dbContext.attendanceprocesseddata
                    .Where(entry => entry.PunchDate >= attendanceStartDate.ToUniversalTime() &&
                                    entry.PunchDate <= attendanceEndDate.ToUniversalTime() &&
                                    entry.CompanyId == comid &&
                                    entry.EmployeeId == empid)
                    .Select(entry => new
                    {
                        entry.PunchDate,
                        entry.Status,
                        CardNo = entry.CardNo ?? string.Empty
                    })
                    .ToListAsync();

                var holidays = await _unitOfWork.holidayRepository.GetPublicHolidaysByCompanyIdAsync(comid, CancellationToken.None);

                var relevantHolidays = holidays.Where(h =>
                    (h.ToDate >= DateOnly.FromDateTime(holidayStartDate) &&
                     h.FromDate <= DateOnly.FromDateTime(holidayEndDate))).ToList();

                var groupedAttendanceData = last12MonthsData
                    .OrderBy(data => data.PunchDate)
                    .GroupBy(order => order.PunchDate.Value.ToString("yyyy-MM"))
                    .ToDictionary(g => g.Key, g => g.ToList());

                var result = new List<MonthlyAttendanceSummary>();

                for (int i = -12; i <= 6; i++)
                {
                    var monthDate = currentMonthStart.AddMonths(i);
                    var monthKey = monthDate.ToString("yyyy-MM");
                    var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
                    var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                    var monthlySummary = new MonthlyAttendanceSummary
                    {
                        Month = monthKey + "-01T00:00:00.000Z",
                        Data = new List<StatusData>()
                    };

                    if (i <= 0 && groupedAttendanceData.ContainsKey(monthKey))
                    {
                        var monthData = groupedAttendanceData[monthKey];

                        foreach (var statusGroup in monthData.GroupBy(sd => sd.Status))
                        {
                            monthlySummary.Data.Add(new StatusData
                            {
                                Status = new DateStatusModel
                                {
                                    Statustext = statusGroup.Key
                                },
                                Date = statusGroup
                                    .Select(order => order.PunchDate.Value.ToLocalTime().ToString())
                                    .ToList()
                            });
                        }
                    }

                    if (i >= -6 && i <= 6)
                    {
                        var monthHolidays = relevantHolidays.Where(h =>
                            (h.FromDate.Year == monthStart.Year && h.FromDate.Month == monthStart.Month) ||
                            (h.ToDate.Year == monthStart.Year && h.ToDate.Month == monthStart.Month))
                            .ToList();

                        if (monthHolidays.Any())
                        {
                            var holidayDates = new List<string>();

                            foreach (var holiday in monthHolidays)
                            {
                                var dateRange = GetDateRange(holiday.FromDate, holiday.ToDate);
                                //var holidayName = string.Empty;

                                foreach (var date in dateRange)
                                {
                                    if (date.Year == monthStart.Year && date.Month == monthStart.Month)
                                    {
                                        //holidayDates.Add(DateTime.Parse($"{date:yyyy-MM-dd}T06:00:00.000Z").ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
                                        holidayDates.Add($"{holiday.HolidaysName}!{DateTime.Parse($"{date:yyyy-MM-dd}T06:00:00.000Z").ToString("yyyy-MM-ddTHH:mm:ss.fffZ")}");
                                    }
                                }
                            }

                            if (holidayDates.Any())
                            {
                                monthlySummary.Data.Add(new StatusData
                                {
                                    Status = new DateStatusModel
                                    {
                                        Statustext = "GH",
                                    },
                                    Date = holidayDates
                                });
                            }
                        }
                    }

                    if (monthlySummary.Data.Any())
                    {
                        result.Add(monthlySummary);
                    }
                }

                result = result
                    .OrderBy(ms => DateTime.Parse(ms.Month))
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                return new List<MonthlyAttendanceSummary>();
            }
        }

        // Helper method to get all dates in a range (inclusive)
        private IEnumerable<DateOnly> GetDateRange(DateOnly start, DateOnly end)
        {
            for (var day = start; day <= end; day = day.AddDays(1))
            {
                yield return day;
            }
        }





        //}

        //public async Task<List<MemberModel>> GetPersonalProfileData(string comid, string userid)
        //{
        //    var query = $"SELECT * from get_emp_profile('{comid}','{userid}')";

        //    var userProfileFromDb = Helper.ExecFunMapListT<MemberModel>(query);

        //    var personalProfile = userProfileFromDb.Select(data => new MemberModel
        //    {
        //        Id = data.Id,
        //        Name = data.Name,
        //        ImageUrl = data.ImageUrl,
        //        Image64 = data.Image64,
        //        Designation = data.Designation,
        //        Department = data.Department,
        //        Email = data.Email,
        //        Phone = data.Phone,
        //        IsFollowing = data.IsFollowing

        //    }).ToList();

        //    await Task.CompletedTask;
        //    return personalProfile;
        //}

        //public async Task<List<ShiftModel>> GetShiftModelData(string comid)
        //{
        //    var shiftListFromDb = await _unitOfWork.Cat_ShiftRepo.GetAllAsync(s => s.ComId == comid);
        //    var shiftList = shiftListFromDb
        //        .Select(data => new ShiftModel
        //        {
        //            ShiftId = data.Id,
        //            ShiftName = data.ShiftName,
        //            StartingTime = DateTimeHelper.ConvertUtcToLocal(data.ShiftIn ?? DateTime.Parse("2000-01-01T02:00:00Z")/*General SHift*/)
        //                          .ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        //            EndingTime = DateTimeHelper.ConvertUtcToLocal(data.ShiftOut ?? DateTime.Parse("2000-01-01T11:00:00Z")/*General SHift*/)
        //                        .ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
        //        }).ToList();

        //    return shiftList;
        //}

        //public async Task<List<Summary>> GetSummaryData(string comid, string empid)
        //{
        //    var totalSummaryList = new List<Summary>();

        //    DateTime currentDate = DateTime.Now;
        //    int daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
        //    DateTime dtFrom = new DateTime(currentDate.Year, currentDate.Month, 1);
        //    DateTime dtTo = new DateTime(currentDate.Year, currentDate.Month, daysInMonth);

        //    var query = $"SELECT * from fun_monthly_attendance_summary('{comid}','{empid}','{dtFrom}','{dtTo}')";

        //    var summaryListFromDb = Helper.ExecFunMapListT<SummaryDTO>(query);

        //    var summaryList = summaryListFromDb.Select(data => new Summary
        //    {
        //        Text = "Total Present days",
        //        Value = data.TtlPresent,
        //        TotalCount = data.TtlWorkinDays,
        //    }).ToList();

        //    var workSummary = new Summary
        //    {
        //        Text = "Total Work done",
        //        Value = 2,
        //        TotalCount = 3,
        //    };
        //    summaryList.Add(workSummary);

        //    await Task.CompletedTask;
        //    return summaryList;
        //}

        //public async Task<List<HolidayData>> GetThisMonthHolidayData(string comid)
        //{
        //    var weekDaySettingsList = await _unitOfWork.Cat_WeekDaySettingsRepo.GetAllAsync(c => c.ComId == comid);
        //    var ThisMonthHolidayList = new List<HolidayData>();
        //    var thisMonthHoliday = new HolidayData();
        //    var DateList = new List<string>();

        //    foreach (var weekDaySettings in weekDaySettingsList)
        //    {
        //        DateTime currentDate = DateTime.Now;

        //        int daysInMonth = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);
        //        for (int day = 1; day <= daysInMonth; day++)
        //        {
        //            DateTime currentDay = new DateTime(currentDate.Year, currentDate.Month, day);
        //            string isocurrentDay = currentDay.ToString("o");

        //            // Check if the current day is in the set weekdays for the current company
        //            if (currentDay.DayOfWeek == (DayOfWeek)weekDaySettings.WeekDayId - 1)
        //            {
        //                var date = isocurrentDay;
        //                DateList.Add(date);
        //            }
        //        }
        //    }

        //    thisMonthHoliday.Status = new DateStatusModel
        //    {
        //        Statustext = "Holiday",
        //    };
        //    thisMonthHoliday.Date = DateList;
        //    ThisMonthHolidayList.Add(thisMonthHoliday);
        //    return ThisMonthHolidayList;
        //}
        //public async Task<bool> IsCompanySetupDone(string comid)
        //{
        //    var company = await _unitOfWork.CompanyRepo.Single(c => c.Id == comid);
        //    if (company.CompanyName == "Default Company")
        //    {
        //        return false;
        //    }
        //    return true;
        //}

    }

}
