using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IKRATemplateRepository : IRepository<KRATemplate, string>
    {
        //Task AddOrUpdateRangeAsync(List<KRATemplateDto> models, string companyId, string userId, CancellationToken token);

        Task<List<KRATemplate>> GetKRATemplateAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<List<DesignationKRATemplateViewModel>> GetKRATemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalKRARecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<KRATemplateViewModel>> GetKraTemplatesAsync(string designationId, string? companyId, CancellationToken token);
        Task<IEnumerable<KRATemplate>> GetKRATemplatesByDesignationIdAsync(string designationId, CancellationToken token);
        Task<List<KRAListDTO>> GetKRAsByDesignationAsync(string designationId, string companyId, CancellationToken token);
    }

}
