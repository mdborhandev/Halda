using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IShiftAdjustRepository : IRepository<ShiftAdjust, string>
    {
        Task<List<string>> AddShiftAdjustmentsAsync(ShiftAdjustDto model, string companyId, string userId, CancellationToken token);
        Task<ShiftAdjust> FindExistingShiftAdjustAsync(string empId, DateTime fromDate, DateTime toDate, string shiftAdjustId, CancellationToken token);
        Task<List<ShiftAdjustDTO>> GetShiftAdjustListAsync(string searchTerm, string startDate, string endDate, string companyId, CancellationToken token, int page = 1, int size = 10);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string startDate, string endDate, string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetEmployeeIdsByCodesAndCompany(List<string> list, string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetShiftIdsByShiftNamesAndCompany(List<string> list, string companyId, CancellationToken token);
    }


}
