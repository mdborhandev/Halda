using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IDepartmentRepository : IRepository<Department, string>
    {
        Task<IList<Department>> GetAllForDropDownAsync(CancellationToken token);
        Task<List<SelectListdto>> GetAllDepartment(string searchTerm, string companyId, string selectedvalue, CancellationToken token);

        Task<List<DepartmentListDTO>> GetDepartmentListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<Department>> GetDepartmentsByCompanyIdAsync(string companyId);
        Task<List<Department>> GetDepartmentListMobileAsync(string companyId, CancellationToken token);
        Task<List<Department>> GetDetailDepartmentListMobileAsync(string companyId, CancellationToken token);

        Task<string> GetOrCreateDepartmentIdAsync(string departmentName, string companyId, CancellationToken token);
        Task<List<Department>> GetAllAsync(string companyId, CancellationToken cancellationToken);
        Task<Dictionary<string, string>> GetDepartmentLookupAsync(string companyId);

        Task<int?> GetSLNo(string comid, CancellationToken token);
    }
}
