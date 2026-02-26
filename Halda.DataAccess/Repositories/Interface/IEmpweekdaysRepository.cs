using Halda.Core.DTO.Attendance;
using Halda.Core.DTO.FilterDTO;
using Halda.Core.Models.Attendance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpweekdaysRepository : IRepository<Empweekdays, string>
    {
        Task<List<Empweekdays>> GetEmpWeekdaysByEmpIdAsync(string empId, CancellationToken token);
        Task<List<string>> GetEmpWeekendsByEmpIdAsync(string empId, CancellationToken token);
        Task<List<EmpListResponseWithWeekdaysDTO>> GetEmployeeListWithWeekdaysAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5, Dictionary<string, FilterDTO.FilterField> filters = null, string isActive = "");
        Task SyncEmployeeWeekdaysFromCompanyAsync(string employeeId, string companyId);
    }
}
