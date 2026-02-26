using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ILeaveRepository : IRepository<Leave, string>
    {
        Task<List<Leave>> GetLeaveListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<SelectListdto>> GetAllLeaves(string searchTerm, string companyId, CancellationToken token);

        Task<Leave?> GetByDisplayNameAndCompanyIdAsync(string displayName, string companyId);
        Task<Leave?> GetLeaveDetailsById(string leaveTypeId, string companyId, CancellationToken token);
        Task<List<LeaveDto>> GetLeavesByEmployeeType(string emptype,string empst, string empId, string companyId, CancellationToken token);
    }
}
