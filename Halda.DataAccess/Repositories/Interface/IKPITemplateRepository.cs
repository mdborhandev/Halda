using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IKPITemplateRepository : IRepository<KPITemplate, string>
    {
        Task<List<KPITemplateViewModel>> GetKPITemplatesAsync(string designationId, CancellationToken token);
        Task<List<DesignationKPITemplateViewModel>> GetKPITemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalKPIRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<IEnumerable<KPITemplate>> GetKPITemplatesByDesignationIdAsync(string designationId, CancellationToken token);
    }
}
