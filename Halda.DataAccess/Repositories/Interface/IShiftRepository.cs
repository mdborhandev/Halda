using Halda.Core.DTO;
using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IShiftRepository : IRepository<Shift, string>
    {
        Task<List<Shift>> GetShiftListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<object>> GetAllShifts(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<List<Shift>> GetShiftList(string searchTerm, string companyId, CancellationToken token); // Mobile
        Task<string> GetOrCreateShiftIdAsync(string shiftName, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetShiftTypesAsync(string searchTerm, CancellationToken token);
        Task<int?> GetSLNo(string comid, CancellationToken token);
    }
}