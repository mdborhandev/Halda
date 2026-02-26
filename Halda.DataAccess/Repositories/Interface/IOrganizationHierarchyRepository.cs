using Halda.Core.DTO.Learning;
using Halda.Core.DTO.LearningUser;
using Halda.Core.DTO.OrganizationFlowchart;
using Halda.Core.Models.Hierarchy;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Halda.DataAccess.Repositories.Implementation.OrganizationHierarchyRepository;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IOrganizationHierarchyRepository : IBaseRepository<OrganizationHierarchy, string>
    {
        Task<IEnumerable<Designation>> GetDesignationHierarchyDataAsync(string companyId, string? departmentId = null, int? depth = null);
        Task<IEnumerable<Department>> GetDepartmentHierarchyDataAsync(string companyId, int? depth = null);
        Task<IEnumerable<EmployeeHierarchyResult>> GetEmployeeHierarchyDataAsync(string companyId, int? depth = null);
        Task<IEnumerable<TeamHierarchyResult>> GetTeamHierarchyDataAsync(string companyId, string teamname);
        Task<IEnumerable<StateBarDataResult>> GetStateByAttribute(string companyId, string departmentId = null, string attribute = null, Dictionary<string, List<string>> filters = null);
        Task<List<string>> GetUniqueAttributeValues(string companyId, string attributeName);
        Task<List<string>> GetUniqueTeamNamesAsync(string companyId);
        Task<List<(string ProjectId, string ProjectName)>> GetUniqueProjectsAsync(string companyId);
        Task<List<ProjectHierarchy>> GetProjectHierarchyByProjectIdAsync(string projectId);
        Task<Dictionary<string, int>> GetEmployeeStatisticsAsync(string companyId);
        Task<Dictionary<int, int>> GetEmployeeCountByDepthAsync(string companyId, int? maxDepth = null);
        Task<Dictionary<string, List<StateBarDataResult>>> GetStateByAttributeforDepartments(string companyId, string attribute = null);
        Task<Dictionary<string, object>> GetServiceLengthStatisticsAsync(string companyId);



        //After Design Update

        Task<IEnumerable<DesignationEmployeesDto>> GetDesignationsByCompanyIdAsync(string cid);
        Task<IEnumerable<DesignationEmployeesDeatilsDto>> GetDesignationWithEmployeesByCompanyIdAsync(string cid);
        Task<IEnumerable<DepartmentEmployeesDto>> GetDepartmentsByCompanyIdAsync(string cid);
        Task<IEnumerable<DepartmentEmployeesDetailsDto>> GetDepartmentsWithEmployeesByCompanyIdAsync(string cid);
        Task<List<Employee>> GetEmployeesByIdsAsync(List<string> employeeIds);





        Task<List<EmployeeRetirementInfoDto>> GetEmployeeRetirementInfoAsync(string companyId);




        //Vacency Chart
        Task<List<EntityDesignationHierarchyDto>> GetDesignationHierarchyByAttributeAsync(string companyId, string attribute);

        //Retirement Chart
        Task<List<RetirementGroupDto>> GetRetirementInfoByAttributeAsync(string companyId, string attribute);
    }

}
