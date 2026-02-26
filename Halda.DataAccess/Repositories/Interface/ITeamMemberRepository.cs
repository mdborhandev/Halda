using Halda.Core.DTO.FilterDTO;
using Halda.Core.DTO.Onboarding;
using Halda.Core.Models.Onboarding;
using static Halda.Core.DTO.FilterDTO.FilterDTO;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ITeamMemberRepository : IRepository<EmployeeTeam, string>
    {
        Task<(List<Employee> Employees, int TotalCount)> GetTeamMemberListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int pageSize = 5, Dictionary<string, FilterDTO.FilterField> filters = null);
        Task<List<TeamMemberDTO>> GetValidateTeamMember(string searchTerm, string employeeId, string companyId, CancellationToken token);
        Task<List<EmpListResponseDTO>> GetTeamMemberListbyApp(string searchTerm, string? departmentId, string employeeId, string companyId, string userId, CancellationToken token);

    }
}
