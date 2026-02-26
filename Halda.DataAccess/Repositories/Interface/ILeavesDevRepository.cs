using Halda.Core.Models.AttendanceTemp;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ILeavesDevRepository : IRepository<LeavesDev, string>
    {
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<LeavesDev>> GetLeaveListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
    }

}
