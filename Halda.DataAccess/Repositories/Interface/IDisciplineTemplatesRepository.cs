using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IDisciplineTemplatesRepository : IRepository<DisciplineTemplate, string>
    {
        Task AddOrUpdateRangeAsync(List<DisciplineTemplateDto> models, string companyId, string userId, CancellationToken token);
        Task<bool> DeleteByDesignationIdAsync(string designationId, string companyId);
        Task <List<DisciplineTemplateViewModel>> GetDisciplineTemplatesAsync(string designationId, CancellationToken token);

        Task<List<DesignationDisiciplineTemplateViewModel>> GetDisciplineTemplatesByDesignationAsync(string searchquery, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalDisciplineRecordCountAsync(string searchquery, string companyId, CancellationToken token);
    }
}
