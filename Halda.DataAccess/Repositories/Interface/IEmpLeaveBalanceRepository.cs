using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;
using Halda.DataAccess.Repositories.RawQueryHelper;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpLeaveBalanceRepository : IRepository<EmpLeaveBalance, string>
    {
        Task<List<Leave>> GetLeavesByCompanyIdAsync(string companyId, CancellationToken token);

        Task<EmpBalanceListResponse> GetLeaveBalanceListAsync(EmpBalanceRequest request, CancellationToken token);

        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<int> GetTotalEmployeeCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<EmpLeaveBalance>> GetLeaveBalanceByYearAsync(string empId,string comid, int year, CancellationToken token);

        Task<string> UpdateLeaveBalancesAsync(int year, List<LeaveBalanceUpdate> leaveBalanceUpdates, string comId, string userId);
    }
}
