using Halda.Core.DTO;
using Halda.Core.DTO.PreOnboarding;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IEmployeeChecklistAdminRepository : IRepository<EmployeeChecklistAdmin, string>
    {
        Task<List<DesignationChecklistViewModel>> GetCheckListAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<DesignationChecklistViewModel> GetDesignationCheckListAsync(string designationId, string companyId, CancellationToken token);
        Task<IEnumerable<EmployeeChecklistAdmin>> GetAllByDepartmentIdAsync(string departmentId, CancellationToken token);

        Task<List<SelectListdto>> GetAllEmployeeChecklistAdmins(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<bool> TemplateActivation(TemplateActivationDTO templateActivationDTO, CancellationToken token);
        Task<bool> TemplateUpdate(string comId, CancellationToken token);
        Task<int> GetTotalCheckListRecordCountAsync(string searchquery, string companyId, CancellationToken token, string fromDate, string toDate);
        Task<int> GetTotalCheckListRecordCountAsync(string searchquery, string companyId, CancellationToken token);
    }
}
