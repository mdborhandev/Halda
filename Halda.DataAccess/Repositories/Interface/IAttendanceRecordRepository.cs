using Halda.Core.Models.Performance;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAttendanceRecordRepository : IRepository<AttendanceRecord, string>
    {
        Task<AttendanceRecord?> GetEmployeeAttendanceAsync(
        string appraisalCycleId,
        string empId,
        string companyId,
        string userId,
        CancellationToken token = default);

        Task<AttendanceRecord> UpsertFromPmsAsync(
            string companyId,
            string appraisalCycleId,
            string empId,
            AttendancePmsDto dto,
            CancellationToken cancellationToken = default);
    }
}
