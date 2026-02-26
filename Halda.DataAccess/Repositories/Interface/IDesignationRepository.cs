using Halda.Core.DTO;
using Halda.Core.DTO.Administration;
using Halda.Core.DTO.LearningAdmin;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IDesignationRepository : IRepository<Designation, string>
    {
        //Task<IList<Designation>> GetAllForDropDownAsync(CancellationToken token);
        Task<List<SelectListdto>> GetAllDesignation(string searchTerm, string departmentId, string companyId, string selectedvalue, CancellationToken token);

        Task<List<DesignationListDTO>> GetDesignationListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<List<DesignationDTO>> GetSimpleDesignationListAsync(string searchterm, string companyId, CancellationToken token); // Mobile
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        IQueryable<Designation> Query();
        Task<string> GetDesigNameByIdAsync(string did, CancellationToken cancellationToken);
        Task<List<Designation>> GetDesignationsByDepartmentAndCompanyAsync(string deptId, string companyId);
        Task UpdateDesignationsSerialAsync(Dictionary<string, string> serialDictionary);
        Task<List<Designation>> GetContinuousDesignationsAsync(string deptId, string companyId, string givenDesigId);
        Task<IEnumerable<Designation>> GetDesignationsByDepartmentAsync(string departmentId, string companyId, CancellationToken token);

        //Task<List<DesignationDTO>> GetSimpleDesignationListAsync(string searchterm, string companyId, CancellationToken token); // Mobile
        Task<string> GetOrCreateDesignationIdAsync(string designationName, string companyId, string departmentId, CancellationToken token);
        Task<DesignationDto> GetDesignationWithDepartmentNameById(string designationId);
        Task<List<SelectListdto>> GetDesigWithDept(string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetDesignationLookupAsync(string companyId);
        Task<int?> GetSLNo(string comid, CancellationToken token);
        Task<string> GetOrCreateDesignationIdAsync(string designationName, string deptName, string companyId, string userId, CancellationToken token);
        Task<List<SelectListdto>> GetAllDesignations(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
    }
}
