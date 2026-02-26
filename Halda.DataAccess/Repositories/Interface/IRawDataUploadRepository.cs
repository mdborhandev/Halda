using Halda.Core.DTO.Attendance;
using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IRawDataUploadRepository : IRepository2nd<RawDataUpload, string>
    {
        Task<(List<RawDataMainDTO> Data, int TotalCount)> GetRawDataMain(DateTime? from, DateTime to, string companyId, int pageNumber, int pageSize, CancellationToken token);
        Task<(List<RawDataUploadsDTO> Data, int TotalCount)> GetRawDataUploads(DateTime? from, DateTime to, string searchQuery, float timezoneOffset, string companyId, int pageNumber, int pageSize, CancellationToken token);
        Task<Dictionary<string, IEnumerable<object>>> GetAttendanceDataAsync(DateTime date, string comId);
        Task<Dictionary<string, IEnumerable<object>>> GetLast7DaysAttendanceData(DateTime startDate, DateTime endDate, string comId, string employeeId);
        Task<RawDataRangeDto> GetRawDataRangeAsync(string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetEmployeeIdsByFingerIdsAndCompany(List<string> list, string companyId, CancellationToken token);
    }
}