using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Offboarding;
using Halda.Core.Enums;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Microsoft.EntityFrameworkCore;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmpReleaseRepository : IBaseRepository<EmpRelease, string>
    {
        Task<IEnumerable<EmpRelease>> GetAllWithEmployeeDetailsAsync();
        Task<List<Employee>> GetEmployeesAsync(string companyId);
        Task<IEnumerable<EmpReleaseDto>> GetAllReleases(string companyId, string searchTerm, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<EmpRelease> GetReleaseByIdAsync(string id);
        //void SaveRelease(EmpRelease release);
        void AddRelease(EmpRelease release);
        void UpdateRelease(EmpRelease release);

        Task AddReleaseAsync(EmpRelease release);
        Task UpdateReleaseAsync(EmpRelease release);
        Task<bool> DeleteReleaseAsync(string id);

        Task<(bool exists, string releaseId, bool isDeleted)> CheckEmployeeReleaseExistsAsync(string empId);

        Task<List<Employee>> GetAllEmployeesAsync(string companyId);

        Task SetEmployeeInactiveAsync(string empId, string companyId);

        Task<string> GetEmployeeIdByCodeAndCompany(string employeeCode, string companyId, CancellationToken cancellationToken);
        Task<bool> CheckResignRequestWithStatusAsync(string empId, Status status);
        Task<string> CalculateServiceLength(string empId, DateTime submitDate, string companyId);
        Task<string> CalculateNoticeDayServed(DateTime submitDate, DateTime releaseDate, string companyId);
        // Add this to IEmpReleaseRepository interface
        Task UpdateReleaseFromResignRequestAsync(
            string releaseId,
            string empId,
            DateTime releaseDate,
            string releaseType,
            DateTime lastPresentDate,
            DateTime submitDate,
            string remarks,
            string resignLetter,
            string documentPath,
            string companyId,
            string userId,
            string serviceLength,
            string noticeDayServed);
    }
}