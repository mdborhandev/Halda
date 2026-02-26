using Halda.Core.Models.Attendance;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpLeaveableRepository : IRepository<EmpLeaveAvail, string>
    {
        Task<bool> ExistsInDateRangeAsync(string employeeId, DateTime fromDate, DateTime toDate, string? excludeId = null);
        Task<List<EmpLeaveAvailDto>> GetLeaveAdjustListAsync(bool pending, string searchTerm, string startDate, string endDate, string companyId, CancellationToken token, int page = 1, int size = 10);

        Task<int> GetTotalRecordCountAsync(bool pending, string searchTerm, string startDate, string endDate, string companyId, CancellationToken token);

        Task<List<EmpLeaveAvailDto>> GetEmployeeLeaveAvailListAsync(string employeeId, string searchTerm, string startDate, string endDate, string companyId, CancellationToken token, int page = 1, int size = 10);
        Task<int> GetTotalRecordCountForEmployeeAsync(string employeeId, string searchTerm, string startDate, string endDate, string companyId, CancellationToken token);

        Task<EmpLeaveAvailDto?> GetEmployeeLeaveAvailByIdAsync(string id, CancellationToken token);

        Task<EmpLeaveAvail> GetByTableValueIdAsync(string tableValueId, CancellationToken token);

       Task<List<string>> GetOverlappingEmployeeIdsAsync(DateTime fromDate, DateTime toDate, string cmpId);
        Task<EmpLeaveAvailDto?> GetLeaveableByIdAsync(string leaveableId, CancellationToken token);


    }
}
