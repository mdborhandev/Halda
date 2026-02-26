using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AttendanceRecordRepository : BaseRepository<AttendanceRecord, string>, IAttendanceRecordRepository
    {
        public AttendanceRecordRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<AttendanceRecord?> GetEmployeeAttendanceAsync(
        string appraisalCycleId,
        string empId,
        string companyId,
        string userId,
        CancellationToken token = default)
        {
            return await _dbContext.attendanceRecords
                .Include(a => a.Employee)
                .Include(a => a.AppraisalCycle)
                .FirstOrDefaultAsync(a =>
                    a.EmpID == empId &&
                    a.AppraisalCycleId == appraisalCycleId &&
                    a.CompanyId == companyId &&
                    !a.IsDelete,
                    token);
        }


        public async Task<AttendanceRecord> UpsertFromPmsAsync(
            string companyId,
            string appraisalCycleId,
            string empId,
            AttendancePmsDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            // Step 1: Existing record খুঁজি
            var existingList = await this.GetByConditionAsync(
                x => x.CompanyId == companyId &&
                     x.EmpID == empId &&
                     x.AppraisalCycleId == appraisalCycleId,
                cancellationToken);

            var existing = existingList.FirstOrDefault();

            AttendanceRecord record;

            if (existing != null)
            {
                // Existing record আছে → আমরা এটাই আপডেট করবো
                record = existing;

                // তোমার BaseRepository-এর EditAsync() কল করো (যদিও EF Core-এর জন্য লাগে না, কিন্তু তোমার স্টাইল মেইনটেইন করার জন্য)
                // EditAsync() সাধারণত EntityState.Modified করে দেয়
                record.DateUpdated = DateTime.UtcNow; // আপডেট টাইম সেট করো
            }
            else
            {
                // নতুন রেকর্ড
                record = new AttendanceRecord
                {
                    Id = Guid.NewGuid().ToString(),
                    CompanyId = companyId,
                    AppraisalCycleId = appraisalCycleId,
                    EmpID = empId,
                    DateAdded = DateTime.UtcNow,
                    DateUpdated = DateTime.UtcNow,
                    IsFetchFromAttendacne = true
                };

                await this.AddAsync(record); // নতুন → Add
            }

            // Step 2: Mapping (দুই ক্ষেত্রেই)
            record.PresentDays = dto.P;
            record.AbsentDays = dto.A;
            record.Weekends = dto.W;
            record.Holidays = dto.H;
            record.LeaveDays = dto.LV;
            record.LateDays = dto.latedays;
            record.TotalWorkingDays = dto.totalworkingdays;
            record.TotalLateDuration = ParseTimeSpan(dto.lateduration);
            record.TotalOvertimeDuration = ParseTimeSpan(dto.totalotduration);
            record.UserRemarks = dto.remarks;
            record.UserDocument = $"{dto.employee_name} - {dto.designation} ({dto.department})".Trim();

            // এখানে EditAsync() কল করো → শুধু যদি existing থাকে
            if (existing != null)
            {
                await this.EditAsync(record); // এটা তোমার BaseRepository-এর মেথড
            }
            // নতুন রেকর্ডের ক্ষেত্রে EditAsync() লাগবে না → AddAsync() যথেষ্ট

            return record;
        }

        //private static int ParseTimeSpan(string timeStr)
        //{
        //    if (string.IsNullOrWhiteSpace(timeStr) || timeStr.Trim() == "00:00")
        //        return 0;

        //    // Handle formats: "02:30", "125:45", "00:05"
        //    if (TimeSpan.TryParseExact(timeStr, new[] { @"hh\:mm", @"h\:mm", @"hh\:mm\:ss" }, null, out var ts))
        //    {
        //        return (int)ts.TotalMinutes;
        //    }

        //    return 0;
        //}

        private static int ParseTimeSpan(string timeStr)
        {
            if (string.IsNullOrWhiteSpace(timeStr) || timeStr.Trim() == "00:00")
                return 0;

            return TimeSpan.TryParseExact(timeStr, new[] { @"hh\:mm", @"h\:mm", @"h\:mm\:ss", @"hh\:mm\:ss" },
                   null, System.Globalization.TimeSpanStyles.None, out var ts)
                   ? (int)ts.TotalMinutes
                   : 0;
        }
    }

}
