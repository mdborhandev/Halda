using Halda.Core.DTO.FilterDTO;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IOffboardingChecklistRepository : IBaseRepository<OffboardingChecklist, string>
    {
        Task<List<DesignationOffBoardingChecklistViewModel>> GetOffBoardingCheckListAsync(string searchTerm, string companyId, CancellationToken token);
        Task<IEnumerable<OffboardingChecklist>> GetAllByDepartmentIdAsync(string departmentId, CancellationToken token);

        Task<bool> SaveUserOffboardingChecklistAsync(SaveUserOffboardingChecklistRequest request, string companyId, string employeeId, CancellationToken token);
        Task<DesignationOffBoardingChecklistViewModel> GetDesignationOffboardingCheckListAsync(string designationId, string companyId, CancellationToken token);

        Task<List<UserOffboardChecklistDto>> GetUserOffboardingChecklistAsync(
    string employeeId,
    string companyId,
    CancellationToken token,
    Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<List<UserOffboardChecklistDto>> GetSavedChecklistDataAsync(string employeeId, string companyId, CancellationToken token);
    }
}
