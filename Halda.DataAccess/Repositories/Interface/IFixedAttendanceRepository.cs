using Halda.Core.DTO;
using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFixedAttendanceRepository : IBaseRepository<FixedAttendance, string>
    {
        Task UpdateFixedAttendance(FxAttendanceDTO fixedAttendance, CancellationToken token);
        Task SetAttendanceApp(RawDataUploadApp rawData);
        Task<List<SelectListdto>> GetAttendanceStatusesAsync(string searchTerm, string companyId, CancellationToken token);
    }
}
