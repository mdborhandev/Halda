using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IProjectAppraisalRepository : IRepository<ProjectAppraisal, string>
    {
        Task<List<ProjectListDTO>> GetProjectListAsync(
        string companyId,
        string? cycleId,
        string searchTerm,
        CancellationToken token,
        int page = 1,
        int size = 5);

        Task<int> GetTotalRecordCountAsync(
    string companyId,
    string? cycleId,
    string searchTerm,
    CancellationToken token);
        Task<List<ProjectAppraisal>> GetProjectAppraisalsAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task AddOrUpdateAsync(ProjectAppraisal model, string companyId, string userId, CancellationToken token);
       Task<ProjectAppraisal?> GetProjectByIdAsync(string id, CancellationToken cancellationToken);
        Task<ProjectAppraisal?> GetProjectWithDetailsAsync(string projectId, CancellationToken token);
    }

}
